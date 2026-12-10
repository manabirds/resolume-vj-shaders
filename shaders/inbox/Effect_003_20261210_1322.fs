/*{
  "ISFVSN": "2.0",
  "TYPE": "IMAGE",
  "INPUTS": [
    { "NAME": "inputImage", "TYPE": "image" },
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "kaleidoSegments", "TYPE": "float", "DEFAULT": 6.0, "MIN": 1.0, "MAX": 16.0 },
    { "NAME": "zoomPulse", "TYPE": "float", "DEFAULT": 0.4, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "aberration", "TYPE": "float", "DEFAULT": 0.05, "MIN": 0.0, "MAX": 0.2 },
    { "NAME": "glitchAmount", "TYPE": "float", "DEFAULT": 0.35, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.15, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 1.5 }
  ]
}*/

vec3 rgb2hsv(vec3 c) {
    vec4 K = vec4(0.0, -1.0 / 3.0, 2.0 / 3.0, -1.0);
    vec4 p = mix(vec4(c.bg, K.wz), vec4(c.gb, K.xy), step(c.b, c.g));
    vec4 q = mix(vec4(p.xyw, c.r), vec4(c.r, p.yzx), step(p.x, c.r));
    float d = q.x - min(q.w, q.y);
    float e = 1.0e-10;
    return vec3(abs(q.z + (q.w - q.y) / (6.0 * d + e)), d / (q.x + e), q.x);
}

vec3 hsv2rgb(vec3 c) {
    vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
    vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
    return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

void main() {
    vec2 uv = gl_FragCoord.xy / RENDERSIZE.xy;
    vec2 p = uv - 0.5;
    p.x *= RENDERSIZE.x / RENDERSIZE.y;

    float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0);
    float bassMod = max(audioBass, beat * 0.5);

    // BPM-synced scanline displacement
    float scanY = floor(uv.y * 30.0);
    float scanNoise = fract(sin(scanY * 12.9898 + floor(TIME * speed * 8.0)) * 43758.5453);
    float glitch = step(1.0 - glitchAmount * 0.4, scanNoise) * (scanNoise - 0.5) * (0.08 + bassMod * 0.08);
    p.x += glitch;

    // Kaleidoscopic mirror folding
    float r = length(p);
    float a = atan(p.y, p.x) + TIME * speed * 0.2;
    float seg = 6.2831853 / max(1.0, floor(kaleidoSegments));
    a = abs(mod(a, seg) - seg * 0.5);
    p = vec2(cos(a), sin(a)) * r;

    // Radial zoom & pulse
    float zoom = 1.0 - zoomPulse * (0.2 + 0.3 * bassMod);
    vec2 foldedUV = p * zoom + 0.5;
    foldedUV.x = 0.5 + (foldedUV.x - 0.5) * (RENDERSIZE.y / RENDERSIZE.x);

    // Chromatic aberration split sampling
    float split = aberration * (0.5 + bassMod * 0.8);
    vec2 dir = normalize(uv - 0.5 + 0.0001) * split;

    float cr = IMG_NORM_PIXEL(inputImage, clamp(foldedUV + dir, 0.0, 1.0)).r;
    float cg = IMG_NORM_PIXEL(inputImage, clamp(foldedUV, 0.0, 1.0)).g;
    float cb = IMG_NORM_PIXEL(inputImage, clamp(foldedUV - dir, 0.0, 1.0)).b;
    vec3 col = vec3(cr, cg, cb);

    // Saturation and Hue processing
    vec3 hsv = rgb2hsv(col);
    hsv.x = fract(hsv.x + hueShift + beat * 0.08);
    hsv.y = clamp(hsv.y * (1.1 + bassMod * 0.3), 0.0, 1.0);
    col = hsv2rgb(hsv);

    // Glow compression & edge contrast
    vec3 glow = pow(col, vec3(2.2)) * glowIntensity;
    col = clamp(col + glow, 0.0, 1.0);
    col = col / (1.0 + col * 0.25);

    gl_FragColor = vec4(col, 1.0);
}