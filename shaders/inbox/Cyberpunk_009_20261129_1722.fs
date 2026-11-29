/*{version: "2.0",title: "Cyber Grid Laser Scanner",description: "Futuristic cyberpunk holographic laser grid and HUD telemetry scanner with smooth neon depth and audio reactive pulse.",inputs: [{name: "speed",type: "float",label: "Time Speed",default: 0.8,min: 0.1,max: 3.0},{name: "hueShift",type: "float",label: "Hue Shift",default: 0.0,min: 0.0,max: 1.0},{name: "gridScale",type: "float",label: "Grid Scale",default: 5.0,min: 1.0,max: 15.0},{name: "laserSpeed",type: "float",label: "Laser Speed",default: 1.5,min: 0.2,max: 5.0},{name: "scanIntensity",type: "float",label: "Scan Intensity",default: 0.7,min: 0.0,max: 1.0},{name: "pulse",type: "float",label: "Pulse/Beat",default: 0.5,min: 0.0,max: 1.0},{name: "glitchFlash",type: "float",label: "Glitch Flash (Off by default)",default: 0.0,min: 0.0,max: 1.0}]}*/

vec3 palette(float t, vec3 a, vec3 b, vec3 c, vec3 d) {
    return a + b * cos(6.28318 * (c * t + d));
}

mat2 rotate2d(float angle) {
    float s = sin(angle), c = cos(angle);
    return mat2(c, -s, s, c);
}

void main() {
    vec2 uv = (gl_FragCoord.xy * 2.0 - RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = TIME * speed;

    // Rotate grid slightly for dynamic perspective
    uv *= rotate2d(sin(t * 0.1) * 0.2);

    // Perspective projection simulation
    vec3 p = vec3(uv, 1.0 / (abs(uv.y) + 0.2));
    
    // Laser grid floor & tunnel
    vec2 gridUV = uv * gridScale;
    gridUV.y += t * laserSpeed;
    vec2 grid = fract(gridUV) - 0.5;
    float dGrid = length(grid);
    float line = smoothstep(0.1, 0.02, abs(grid.x)) + smoothstep(0.1, 0.02, abs(grid.y));

    // Hologram HUD rings & telemetry sweep
    float r = length(uv);
    float angle = atan(uv.y, uv.x);
    float sweep = smoothstep(0.0, 0.05, abs(mod(angle - t * 2.0, 6.28318) - 3.14159));
    float rings = sin(r * 30.0 - t * 5.0) * 0.5 + 0.5;
    rings *= smoothstep(1.2, 0.2, r);

    // Neon Color Palette
    vec3 colA = vec3(0.1, 0.8, 0.9);
    vec3 colB = vec3(0.9, 0.1, 0.6);
    vec3 baseColor = palette(hueShift + r * 0.5 + t * 0.05, vec3(0.5), vec3(0.5), vec3(1.0), vec3(0.0, 0.33, 0.67));

    // Combine elements with pulse and scan intensity
    vec3 col = baseColor * line * (1.0 + pulse * 1.5);
    col += colA * rings * scanIntensity;
    col += colB * sweep * scanIntensity * 0.8;

    // Vignette & Depth fade
    col *= smoothstep(1.5, 0.2, r);

    // Safe optional glitch flash (default 0.0)
    float flash = sin(t * 20.0) * 0.5 + 0.5;
    col += vec3(flash * glitchFlash * 0.2);

    float luma = dot(col, vec3(0.299, 0.587, 0.114));
    gl_FragColor = vec4(col, clamp(luma * 1.5, 0.0, 1.0));
}