/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Dynamic RGB Shift & Neon Data Stream Glitch Layer 3 Overlay",
  "TYPE": "generator",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.0, "MAX": 4.0 },
    { "NAME": "uDensity", "TYPE": "float", "DEFAULT": 18.0, "MIN": 4.0, "MAX": 40.0 },
    { "NAME": "uShiftAmount", "TYPE": "float", "DEFAULT": 0.05, "MIN": 0.0, "MAX": 0.2 },
    { "NAME": "uGlowIntensity", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "uHueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/
float hash11(float p) {
    return fract(sin(p * 78.233) * 43758.5453);
}

float hash21(vec2 p) {
    return fract(sin(dot(p, vec2(12.9898, 78.233))) * 43758.5453);
}

vec3 hueRotate(vec3 col, float a) {
    vec3 k = vec3(0.57735);
    float c = cos(a * 6.2831853);
    return col * c + cross(k, col) * sin(a * 6.2831853) + k * dot(k, col) * (1.0 - c);
}

float dataBlock(vec2 p, float t) {
    vec2 grid = floor(p * vec2(1.5, uDensity));
    float h = hash21(grid);
    if (h < 0.65) return 0.0;
    float speed = (hash11(grid.y) - 0.5) * 6.0;
    float flow = fract(p.x * 2.0 + t * speed + h);
    float strip = step(0.3, flow) * step(flow, 0.75);
    return strip * step(0.1, fract(p.y * uDensity));
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) * 0.78539816;
    vec2 tCirc = vec2(cos(t), sin(t));

    float sliceY = floor(uv.y * 12.0);
    float sliceRand = hash11(sliceY + tCirc.x * 0.5);
    float displacement = (step(0.8, sliceRand) * (hash11(sliceY * 2.1) - 0.5)) * uShiftAmount * 2.0;
    
    float rShift = displacement + uShiftAmount * (0.5 + 0.5 * tCirc.x);
    float bShift = -rShift * 0.85;

    float r = dataBlock(uv + vec2(rShift, 0.0), t);
    float g = dataBlock(uv + vec2(displacement * 0.3, 0.0), t);
    float b = dataBlock(uv + vec2(bShift, 0.0), t);

    float scan = sin(uv.y * 300.0 + t * 4.0) * 0.15 + 0.85;
    vec3 col = vec3(r * 1.2, g * 0.9, b * 1.5) * scan;
    col += vec3(0.0, 0.8, 1.0) * g * 0.6;
    col += vec3(1.0, 0.0, 0.6) * r * 0.6;
    col *= uGlowIntensity * (1.0 + audioHigh * 0.8);

    col = hueRotate(col, uHueShift);
    float luma = max(col.r, max(col.g, col.b));
    col *= smoothstep(0.02, 0.08, luma);

    float alpha = uAlphaMode ? clamp(luma * 1.3, 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
