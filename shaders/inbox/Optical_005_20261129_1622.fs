/*{
  "DESCRIPTION": "Dynamic Op-Art Moire interference lattice with hypnotic kinetic motion.",
  "CREDIT": "VJ Shader Expert",
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "density", "TYPE": "float", "DEFAULT": 22.0, "MIN": 5.0, "MAX": 50.0 },
    { "NAME": "twist", "TYPE": "float", "DEFAULT": 1.5, "MIN": 0.0, "MAX": 5.0 },
    { "NAME": "moireScale", "TYPE": "float", "DEFAULT": 1.25, "MIN": 0.5, "MAX": 3.0 },
    { "NAME": "pulse", "TYPE": "float", "DEFAULT": 0.4, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "contrast", "TYPE": "float", "DEFAULT": 1.6, "MIN": 0.5, "MAX": 3.0 }
  ]
}*/

vec3 hsv2rgb(vec3 c) {
    vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
    vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
    return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

mat2 rotate2D(float angle) {
    float s = sin(angle);
    float c = cos(angle);
    return mat2(c, -s, s, c);
}

void main() {
    vec2 st = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = TIME * speed * 0.4;
    
    float r = length(st);
    float a = atan(st.y, st.x);
    
    // Layer 1: Clockwise rotated lattice
    vec2 st1 = rotate2D(t * 0.3 + r * twist) * st;
    float pattern1 = sin((st1.x + st1.y) * density);
    
    // Layer 2: Counter-rotating pattern scaled for Moire interference
    vec2 st2 = rotate2D(-t * 0.4 - r * twist * 0.6) * (st * moireScale);
    float pattern2 = sin((st2.x - st2.y) * density + t);
    
    // Layer 3: Dynamic Lissajous distortion wave
    float pattern3 = sin(density * 0.4 * (st.x * cos(t + r) + st.y * sin(t - r)));

    // Interference synthesis
    float moire = pattern1 * pattern2 + pattern3 * pulse;
    moire = clamp(tan(moire * 0.5) * contrast, -2.0, 2.0);
    float val = smoothstep(-0.3, 0.7, moire);
    
    // Color generation via HSV
    float hue = fract(hueShift + r * 0.25 + val * 0.15 + t * 0.05);
    vec3 col = hsv2rgb(vec3(hue, 0.85, val));
    
    // Inner core glow
    col += vec3(0.2, 0.5, 1.0) * (0.08 / (r + 0.12)) * (1.0 + pulse);
    
    float luma = dot(col, vec3(0.299, 0.587, 0.114));
    gl_FragColor = vec4(col, clamp(luma, 0.0, 1.0));
}