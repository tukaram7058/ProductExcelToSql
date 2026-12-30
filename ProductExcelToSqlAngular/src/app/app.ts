
import { Component, OnInit, ChangeDetectorRef } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ProductService, ProductResponse } from './services/product.service';
import { Product } from './models/product';

@Component({
  selector: 'app-root',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './app.html',
  styleUrl: './app.css'
})
export class App implements OnInit {

  currentView: string = 'all';

  selectedFile!: File;

  products: Product[] = [];
  duplicates: Product[] = [];

  insertedCount = 0;
  deletedCount = 0;
  totalRecords = 0;

  message = '';

  constructor(private productService: ProductService , private cdr:ChangeDetectorRef) {}

  ngOnInit(): void {
    console.log('App component initialized');
    this.getAllProducts();
  }

  onFileSelected(event: Event): void {
    const input = event.target as HTMLInputElement;

    if (input.files && input.files.length > 0) {
      this.selectedFile = input.files[0];
    }
  }

  // Import Excel
  uploadExcel(): void {

    if (!this.selectedFile) {
      this.message = 'Please select an Excel file.';
      return;
    }

    this.productService.importExcel(this.selectedFile).subscribe({
      next: (response: any) => {
        this.insertedCount = response.insertedCount ?? 0;
        this.message = response.message ?? 'Excel imported successfully.';
        this.getAllProducts();
      },
      error: (error) => {
        console.error('Import Error:', error);
        this.message = 'Excel import failed.';
      }
    });
  }

  // Show All Products
  getAllProducts() {
  this.currentView = 'all';

  this.productService.getAllProducts().subscribe({
    next: (data: any) => {

      console.log('Complete API Response:', data);

      this.products = data.products ?? [];
      this.totalRecords = data.totalRecords ?? 0;

      console.log('Products assigned:', this.products);
      console.log('Product count:', this.products.length);

      // Update Angular view
      this.cdr.detectChanges();
    },
    error: (error) => {
      console.error('Error fetching products:', error);
      this.message = 'Unable to load Products.';
    }
  });
}

  // Show Duplicate Products
  getDuplicateProducts(): void {

    this.currentView = 'duplicates';

    this.productService.getDuplicateProducts().subscribe({
      next: (data: ProductResponse) => {
        this.duplicates = data.products ?? [];

        console.log('Duplicate Products:', this.duplicates);
      },
      error: (error) => {
        console.error('Error fetching duplicates:', error);
      }
    });
  }

  // Refresh duplicates without changing the current view
  getDuplicateProductsData(): void {

    this.productService.getDuplicateProducts().subscribe({
      next: (data: ProductResponse) => {
        this.duplicates = data.products ?? [];
      },
      error: (error) => {
        console.error('Error refreshing duplicates:', error);
      }
    });
  }

  // Remove Duplicates
  removeDuplicates(): void {

    if (!confirm('Are you sure you want to remove duplicate products?')) {
      return;
    }

    this.productService.removeDuplicateProducts().subscribe({
      next: (response: any) => {

        console.log('Delete API Response:', response);

        this.deletedCount = response.deletedRecords ?? 0;
        this.message = response.message ?? 'Duplicates removed.';

        // Refresh All Products
        this.getAllProducts();

        // Refresh Duplicate Products
        this.getDuplicateProductsData();
      },
      error: (error) => {
        console.error('Delete Error:', error);
        this.message = 'Unable to remove duplicates.';
      }
    });
  }
}
