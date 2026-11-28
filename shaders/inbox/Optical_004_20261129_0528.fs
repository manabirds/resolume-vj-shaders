/*{
  "DESCRIPTION": "Hypnotic Op-Art moire interference patterns with kinetic Lissajous warping for Resolume Layer 4.",
  "CREDIT": "VJ Shader",
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "moireFreq", "TYPE": "float", "DEFAULT": 25.0, "MIN": 5.0, "MAX": 60.0 },
    { "NAME": "rotationSpeed", "TYPE": "float", "DEFAULT": 0.4, "MIN": -2.0, "MAX": 2.0 },
    { "NAME": "lissajousCurve", "TYPE": "float", "DEFAULT": 3.0, "MIN": 1.0, "MAX": 8.0 },
    { "NAME": "warpIntensity", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "pulseAmount", "TYPE": "float", "DEFAULT": 0.3, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/

mat2 rot(float a) {
    float s = sin(a), c = cos(a);
    return mat2(c, -s, s, c);
}

vec3 hsv2rgb(vec3 c) {
    vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
    vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
    return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

void main() {
    vec2 st = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = TIME * speed;
    
    // Lissajous spatial warp
    vec2 warp;
    warp.x = sin(st.y * lissajousCurve + t) * warpIntensity;
    warp.y = cos(st.x * (lissajousCurve * 0.75) - t * 0.8) * warpIntensity;
    vec2 uv = st + warp;

    // Audio pulse modulation
    float pulse = 1.0 + sin(t * 3.0) * pulseAmount * 0.2;
    uv *= pulse;

    // Dual rotating layers for Moire interference
    vec2 uv1 = rot(t * rotationSpeed) * uv;
    vec2 uv2 = rot(-t * rotationSpeed * 1.3) * uv;

    // Interference patterns
    float pattern1 = sin((uv1.x * uv1.y) * moireFreq + t);
    float pattern2 = cos(length(uv2) * moireFreq - t * 1.5);
    
    float moire = sin(pattern1 * 3.14159 + pattern2 * 3.14159);
    moire = smoothstep(-0.2, 0.2, moire);

    // Op-Art dynamic rings
    float d = length(uv);
    float ring = sin(d * moireFreq * 0.5 - t * 2.0);
    ring = smoothstep(-0.1, 0.1, ring);

    // Combine interference and rings
    float opArt = mix(moire, ring, 0.4);

    // Color mapping
    float hue = fract(hueShift + d * 0.3 + t * 0.05);
    vec3 baseCol = hsv2rgb(vec3(hue, 0.85, 1.0));
    vec3 col = mix(vec3(0.02), baseCol, opArt);

    // Radial aura highlight
    col += hsv2rgb(vec3(fract(hue + 0.3), 0.6, 1.0)) * (1.0 - smoothstep(0.0, 0.6, d)) * 0.3;

    // Output color with luminance standard mapping in alpha for layer transparency
    float luma = dot(col, vec3(0.299, 0.587, 0.114));
    gl_FragColor = vec4(col, luma);
}