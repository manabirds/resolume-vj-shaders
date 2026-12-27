/*{ "ISFVSN": "2.0", "DESCRIPTION": "Live video input is torn apart by sharp RGB channel displacement offsets while rhythmic vertical sync breaks ripple across the frame.", "INPUTS": [ { "NAME": "inputImage", "TYPE": "image" }, { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "glitchAmount", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 2.0 }, { "NAME": "chromaticSplit", "TYPE": "float", "DEFAULT": 0.02, "MIN": 0.0, "MAX": 0.1 }, { "NAME": "scanlineDensity", "TYPE": "float", "DEFAULT": 400.0, "MIN": 50.0, "MAX": 1000.0 } ] }*/
void main() {
    vec2 uv = gl_FragCoord.xy / RENDERSIZE.xy;
    float t = mod(TIME * speed, 8.0);
    
    float glitchTrigger = step(0.92, sin(t * 7.3 + uv.y * 15.0));
    float xOffset = (sin(uv.y * 40.0 + t * 25.0) * 0.05 * glitchAmount * glitchTrigger);
    
    vec2 redCoord = uv + vec2(chromaticSplit + xOffset, 0.0);
    vec2 greenCoord = uv + vec2(xOffset, 0.0);
    vec2 blueCoord = uv - vec2(chromaticSplit - xOffset, 0.0);
    
    float r = IMG_NORM_PIXEL(inputImage, clamp(redCoord, 0.0, 1.0)).r;
    float g = IMG_NORM_PIXEL(inputImage, clamp(greenCoord, 0.0, 1.0)).g;
    float b = IMG_NORM_PIXEL(inputImage, clamp(blueCoord, 0.0, 1.0)).b;
    
    vec3 col = vec3(r, g, b);
    
    // Scanlines
    float scanline = sin(uv.y * scanlineDensity * 3.14159) * 0.15 * glitchAmount;
    col -= scanline;
    
    // Audio reaction boost
    col += vec3(audioBass * 0.2, audioMed * 0.1, audioHigh * 0.25);
    
    gl_FragColor = vec4(col, 1.0);
}
