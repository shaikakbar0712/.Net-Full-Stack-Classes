//Property Decorator
const requiredPropertiesMap = new WeakMap();
export function Required(target, propertyKey) {
    const existingRequiredProps = requiredPropertiesMap.get(target) || [];
    existingRequiredProps.push(propertyKey);
    requiredPropertiesMap.set(target, existingRequiredProps);
}
export function validateRequiredProperties(instance) {
    const prototype = Object.getPrototypeOf(instance);
    const requiredProps = requiredPropertiesMap.get(prototype) || [];
    let isValid = true;
    for (const prop of requiredProps) {
        const value = instance[prop];
        if (value === undefined || value === null || (typeof value === "string" && value.trim() === "")) {
            console.error(`[Validation Error] Property "${prop}" is required on ${prototype.constructor.name} but was empty or missing.`);
            isValid = false;
        }
    }
    if (isValid && requiredProps.length > 0) {
        console.log(`[Validation Success] All required properties (${requiredProps.join(", ")}) passed validation for ${prototype.constructor.name}.`);
    }
    return isValid;
}
//# sourceMappingURL=Required.js.map