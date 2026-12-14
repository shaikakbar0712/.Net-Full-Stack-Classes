export function LogMethod(
  target: Object,
  propertyKey: string,
  descriptor: PropertyDescriptor): PropertyDescriptor {
  const originalMethod = descriptor.value;

  descriptor.value = function (...args: any[]) {
    console.log(`[Method Decorator] Executing method: "${propertyKey}" with arguments:`, JSON.stringify(args));
    
    const result = originalMethod.apply(this, args);
    console.log(`[Method Decorator] Completed method: "${propertyKey}"`);
    return result;
  };

  return descriptor;
}