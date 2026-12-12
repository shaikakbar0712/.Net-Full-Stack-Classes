export function LogClass(constructor: Function): void {
  console.log(`[Class Decorator] Class "${constructor.name}" has been decorated and loaded.`);
}