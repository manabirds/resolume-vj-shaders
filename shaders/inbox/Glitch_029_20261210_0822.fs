/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "High-contrast cyber data-streams with RGB split and slice displacements.",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "sliceGlitch", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "streamDensity", "TYPE": "float", "DEFAULT": 24.0, "MIN": 8.0, "MAX": 64.0 },
    { "NAME": "chromaSplit", "TYPE": "float", "DEFAULT": 0.035, "MIN": 0.0, "MAX": 0.1 },
    { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "primaryColor", "TYPE": "color", "DEFAULT": [0.0, 0.95, 1.0, 1.0] }
  ]
}*/

float hash11(float p) {
    p = fract(p * 0.1031);
    p *= p + 33.33;
    p *= p + p;
    return fract(p);
}

float hash21(vec2 p) {
    vec3 p3 = fract(vec3(p.xyx) * 0.1031);
    p3 += dot(p3, p3.yzx + 33.33);
    return fract((p3.x + p3.y) * p3.z);
}

vec3 rgbHue(vec3 col, float h) {
    vec3 k = vec3(0.57735);
    float c = cos(h * 6.2831853);
    return col * c + cross(k, col) * sin(h * 6.2831853) + k * dot(k, col) * (1.0 - c);
}

float renderStream(vec2 uv, float t) {
    float colIndex = floor(uv.x * streamDensity);
    float colFrac = fract(uv.x * streamDensity) - 0.5;
    float speedRnd = hash11(colIndex * 17.13 + 5.1);
    float flowSpeed = (speedRnd * 1.8 + 0.6) * (1.0 + audioBass * 0.5);
    
    float y = uv.y + t * flowSpeed + hash11(colIndex * 31.7);
    float cell = floor(y * 8.0);
    float cellY = fract(y * 8.0);
    float rndBlock = hash21(vec2(colIndex, cell));
    
    float wire = 1.0 - smoothstep(0.02, 0.14, abs(colFrac));
    float dotPulse = step(0.65, rndBlock) * smoothstep(0.05, 0.45, 1.0 - abs(cellY - 0.5));
    
    float wave = sin(uv.y * 3.5 - t * 4.0 + colIndex * 0.2) * 0.5 + 0.5;
    wave = pow(wave, 3.0);
    
    return wire * (dotPulse * 1.4 + 0.25) * (0.4 + 0.6 * wave);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / RENDERSIZE.y;
    float t = TIME * speed * 1.2;
    
    float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * (0.5 + audioBass * 0.8);
    float sliceY = floor((uv.y + 1.0) * 16.0);
    float sliceRnd = hash11(sliceY + floor(t * 7.0));
    float sliceOffset = (step(0.72, sliceRnd) * (hash11(sliceY * 9.1) - 0.5) * 0.45) * sliceGlitch * (1.0 + beat);
    uv.x += sliceOffset;
    
    float split = chromaSplit * (1.0 + beat * 0.7 + audioHigh * 0.5);
    
    vec2 uvR = uv + vec2(split, 0.0);
    vec2 uvG = uv;
    vec2 uvB = uv - vec2(split, 0.0);
    
    float r = renderStream(uvR, t * 1.05);
    float g = renderStream(uvG, t);
    float b = renderStream(uvB, t * 0.95);
    
    // Horizontal beam flare
    float centerBeam = exp(-abs(uv.y) * 4.5) * (0.3 + 0.7 * beat);
    float beamR = centerBeam * (hash11(floor(t * 12.0) + uvR.x * 2.0) > 0.5 ? 1.0 : 0.0);
    float beamB = centerBeam * (hash11(floor(t * 12.0 + 1.3) + uvB.x * 2.0) > 0.5 ? 1.0 : 0.0);
    
    r += beamR * 0.6;
    b += beamB * 0.6;
    
    vec3 col = vec3(r, g, b);
    
    // Apply base styling
    vec3 tint = primaryColor.rgb;
    col = mix(col, col * tint * 1.8, 0.75);
    
    if (hueShift > 0.001) {
        col = rgbHue(col, hueShift);
    }
    
    col *= glowIntensity;
    // Contrast curve for pure black background & punchy neon highlights
    col = smoothstep(0.08, 0.95, col) * 1.2;
    
    float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    gl_FragColor = vec4(col, alpha);
}