/*{
  "DESCRIPTION": "Controlled digital glitch blocks and fragmented data streams for live VJing.",
  "CREDIT": "ShaderArtist",
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "glitchIntensity", "TYPE": "float", "DEFAULT": 0.4, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "blockDensity", "TYPE": "float", "DEFAULT": 12.0, "MIN": 4.0, "MAX": 30.0 },
    { "NAME": "chromaticAberration", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "scanlineDepth", "TYPE": "float", "DEFAULT": 0.3, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "glow", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.1, "MAX": 2.0 }
  ]
}*/

float hash21(vec2 p) {
    p = fract(p * vec2(123.34, 456.21));
    p += dot(p, p + 45.32);
    return fract(p.x * p.y);
}

vec3 hsv2rgb(vec3 c) {
    vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
    vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
    return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

float dataStream(vec2 uv, float t, float density) {
    vec2 st = uv * vec2(density * 0.6, density);
    vec2 id = floor(st);
    vec2 f = fract(st);
    
    float n = hash21(id);
    float moveSpeed = (n - 0.5) * 2.5 + 0.3;
    float y = fract(f.y + t * moveSpeed);
    
    float line = smoothstep(0.0, 0.08, y) * smoothstep(0.8, 0.1, y);
    float blockMask = step(0.35, hash21(id + floor(t * 3.0)));
    return line * blockMask * step(0.2, n);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / RENDERSIZE.y;
    float t = TIME * speed;

    // Controlled glitch horizontal slice shift
    float glitchTime = floor(t * 10.0);
    float sliceHash = hash21(vec2(floor(uv.y * blockDensity * 0.5), glitchTime));
    if (sliceHash < glitchIntensity * 0.5) {
        uv.x += (hash21(vec2(glitchTime, uv.y)) - 0.5) * glitchIntensity * 0.3;
    }

    // Chromatic aberration separation
    float caOffset = chromaticAberration * 0.025 * (0.6 + 0.4 * sin(t * 3.0));
    float r = dataStream(uv + vec2(caOffset, 0.0), t, blockDensity);
    float g = dataStream(uv, t, blockDensity);
    float b = dataStream(uv - vec2(caOffset, 0.0), t, blockDensity);

    // Background digital grid network
    vec2 gUV = abs(fract(uv * blockDensity * 0.5) - 0.5);
    float gridLine = smoothstep(0.46, 0.49, max(gUV.x, gUV.y));
    vec3 gridCol = vec3(gridLine * 0.15 * glow);

    // Core stream color
    vec3 streamCol = vec3(r, g, b) * glow * 1.5;
    
    // Dynamic Hue color mapping
    vec3 colorHue = hsv2rgb(vec3(fract(hueShift + uv.y * 0.15 + t * 0.03), 0.75, 1.0));
    vec3 finalCol = (streamCol + gridCol) * colorHue;

    // CRT scanline effect
    float scanline = sin(gl_FragCoord.y * 1.5) * 0.5 + 0.5;
    finalCol *= mix(1.0, scanline, scanlineDepth * 0.4);

    // Vignette for depth
    float vignette = smoothstep(1.2, 0.4, length(uv));
    finalCol *= vignette;

    finalCol = clamp(finalCol, 0.0, 1.0);
    float luma = dot(finalCol, vec3(0.299, 0.587, 0.114));

    gl_FragColor = vec4(finalCol, luma);
}