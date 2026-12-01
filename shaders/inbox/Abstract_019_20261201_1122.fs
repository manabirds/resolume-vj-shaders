/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Vibrant swirling neon plasma vortex with rich color domain warping.",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "warpScale", "TYPE": "float", "DEFAULT": 3.0, "MIN": 1.0, "MAX": 8.0 },
    { "NAME": "swirlDensity", "TYPE": "float", "DEFAULT": 1.5, "MIN": 0.5, "MAX": 4.0 },
    { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "colorSaturation", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.5, "MAX": 2.0 }
  ]
}*/

vec3 hsv2rgb(vec3 c) {
    vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
    vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
    return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

float noise(vec2 p) {
    return sin(p.x) * sin(p.y);
}

float fbm(vec2 p) {
    float f = 0.0;
    f += 0.5000 * noise(p); p *= 2.02;
    f += 0.2500 * noise(p); p *= 2.03;
    f += 0.1250 * noise(p); p *= 2.01;
    f += 0.0625 * noise(p);
    return f;
}

void main() {
    vec2 st = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = TIME * speed * 0.4;

    float r = length(st);
    float a = atan(st.y, st.x);

    // Swirl distortion
    a += sin(r * swirlDensity - t * 2.0) * 1.5;
    vec2 p = vec2(cos(a), sin(a)) * r * warpScale;

    // Domain warping
    vec2 q = vec2(0.0);
    q.x = fbm(p + vec2(0.0, 0.0) + t);
    q.y = fbm(p + vec2(5.2, 1.3) + t * 1.2);

    vec2 r_warp = vec2(0.0);
    r_warp.x = fbm(p + 4.0 * q + vec2(1.7, 9.2) + 0.15 * t);
    r_warp.y = fbm(p + 4.0 * q + vec2(8.3, 2.8) + 0.126 * t);

    float f = fbm(p + 4.0 * r_warp);

    // Vibrant color assignment
    float hue = hueShift + f * 0.8 + t * 0.1;
    vec3 baseCol = hsv2rgb(vec3(fract(hue), clamp(colorSaturation, 0.0, 1.0), 1.0));
    
    // Plasma highlights and core glow
    vec3 col = baseCol * (f * f * 3.5 + 0.2);
    col += vec3(0.2, 0.8, 1.0) * pow(clamp(r_warp.x, 0.0, 1.0), 2.0) * 1.5;
    col *= pow(clamp(1.2 - r * 0.8, 0.0, 1.0), 1.5); // Soft vignette

    // Apply glowing intensity and compress highlights
    col *= glowIntensity;
    col = col / (1.0 + col * 0.3);

    gl_FragColor = vec4(col, 1.0);
}