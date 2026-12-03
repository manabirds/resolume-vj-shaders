/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Dynamic swirling neon plasma vortex with vivid iridescent domain warping.",
  "CREDIT": "VJ Shader Programmer",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "vortexSwirl", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.1, "MAX": 3.0 },
    { "NAME": "warpScale", "TYPE": "float", "DEFAULT": 2.5, "MIN": 0.5, "MAX": 5.0 },
    { "NAME": "colorSaturation", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.5, "MAX": 2.0 },
    { "NAME": "contrast", "TYPE": "float", "DEFAULT": 1.1, "MIN": 0.5, "MAX": 2.0 },
    { "NAME": "brightness", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.2, "MAX": 1.5 }
  ]
}*/

vec3 hsv2rgb(vec3 c) {
    vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
    vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
    return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

float fbm(vec2 p) {
    float total = 0.0;
    float amp = 0.5;
    for(int i = 0; i < 4; i++) {
        total += (sin(p.x) * cos(p.y)) * amp;
        p = p * 2.1 + vec2(1.7, 9.2);
        amp *= 0.5;
    }
    return total;
}

void main() {
    vec2 st = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = TIME * speed;
    
    float r = length(st);
    float a = atan(st.y, st.x);
    
    // Swirl effect
    a += sin(r * 4.0 - t) * vortexSwirl;
    vec2 p = vec2(cos(a), sin(a)) * r * warpScale;
    
    // Domain Warping
    vec2 q = vec2(0.0);
    q.x = fbm(p + vec2(0.0, t * 0.4));
    q.y = fbm(p + vec2(5.2, 1.3 + t * 0.3));
    
    vec2 r_warp = vec2(0.0);
    r_warp.x = fbm(p + 4.0 * q + vec2(1.7 - t * 0.5, 9.2));
    r_warp.y = fbm(p + 4.0 * q + vec2(8.3, 2.8 + t * 0.3));
    
    float f = fbm(p + 4.0 * r_warp);
    
    // Color synthesis
    float baseHue = fract(hueShift + f * 0.4 + r * 0.3 + t * 0.05);
    vec3 col = hsv2rgb(vec3(baseHue, colorSaturation, 1.0));
    
    // High dynamic range contrast adjustments
    col *= (f * f * 3.5 + 0.4);
    col = pow(max(col, vec3(0.0)), vec3(contrast));
    col *= brightness;
    
    // Soft vignette/dark edge compression
    col *= smoothstep(1.5, 0.2, r * 0.6);
    
    // Soft highlight compression (anti-whiteout)
    col = col / (1.0 + col * 0.25);
    
    gl_FragColor = vec4(col, 1.0);
}