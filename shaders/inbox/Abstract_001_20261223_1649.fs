/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Layer 4 Vibrant Neon Fluid Aurora Waves",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "warpDensity", "TYPE": "float", "DEFAULT": 3.0, "MIN": 1.0, "MAX": 6.0 },
    { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 1.1, "MIN": 0.5, "MAX": 2.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
#define TWO_PI 6.28318530718

vec3 palette(in float t) {
    vec3 a = vec3(0.5, 0.5, 0.5);
    vec3 b = vec3(0.5, 0.5, 0.5);
    vec3 c = vec3(1.0, 1.0, 1.0);
    vec3 d = vec3(0.0, 0.333, 0.667) + hueShift;
    return a + b * cos(TWO_PI * (c * t + d));
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * speed, 8.0) * TWO_PI / 8.0;
    float bass = pow(clamp(audioBass, 0.0, 1.0), 2.5);

    vec2 p = uv * warpDensity;
    
    // 3-Octave domain warping
    for (int i = 1; i <= 3; i++) {
        float fi = float(i);
        p.x += 0.4 / fi * sin(fi * 2.0 * p.y + t + bass * 0.5);
        p.y += 0.4 / fi * cos(fi * 2.0 * p.x + t + bass * 0.5);
    }

    float wave = sin(p.x + p.y + t);
    float rib = 0.015 / (abs(sin(p.x * 2.0 + t) - p.y * 0.5) + 0.03);

    vec3 col = palette(wave * 0.5 + t * 0.1);
    col += vec3(1.0, 0.8, 0.9) * rib * 0.7;
    col *= glowIntensity;

    // Edge vignette
    col *= smoothstep(1.3, 0.3, length(uv));
    col = col / (1.0 + col * 0.25);
    gl_FragColor = vec4(clamp(col, 0.0, 1.0), 1.0);
}
