export function LogMethod(target, propertyKey, descriptor) {
    const originalMethod = descriptor.value;
    descriptor.value = function (...args) {
        console.log(`[Method Decorator] Executing method: "${propertyKey}" with arguments:`, JSON.stringify(args));
        const result = originalMethod.apply(this, args);
        console.log(`[Method Decorator] Completed method: "${propertyKey}"`);
        return result;
    };
    return descriptor;
}
//# sourceMappingURL=LogMethod.js.map