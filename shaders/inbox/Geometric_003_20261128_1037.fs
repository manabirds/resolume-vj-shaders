/*{
  "DESCRIPTION": "Hypnotic sacred geometry mandala tunnel with glowing fractal wireframe dynamics.",
  "CREDIT": "VJ Shader Specialist",
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.2, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "symmetry", "TYPE": "float", "DEFAULT": 8.0, "MIN": 3.0, "MAX": 16.0 },
    { "NAME": "ringDensity", "TYPE": "float", "DEFAULT": 4.0, "MIN": 1.0, "MAX": 10.0 },
    { "NAME": "tunnelDepth", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 3.0 },
    { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.1, "MAX": 2.0 },
    { "NAME": "pulseAudio", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 2.0 }
  ]
}*/

vec3 hsv2rgb(vec3 c) {
    vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
    vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
    return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

mat2 rot(float a) {
    float s = sin(a), c = cos(a);
    return mat2(c, -s, s, c);
}

void main() {
    vec2 st = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = TIME * speed * 0.5;
    
    float r = length(st);
    float a = atan(st.y, st.x);
    
    float N = max(3.0, floor(symmetry));
    float segment = 6.28318530718 / N;
    a = mod(a + t * 0.15, segment) - 0.5 * segment;
    
    vec2 p = vec2(cos(a), sin(a)) * r;
    float z = log(r + 0.001) * tunnelDepth - t * 0.6;
    float angle = atan(p.y, p.x);
    
    vec3 col = vec3(0.0);
    float accum = 0.0;
    
    for (int i = 0; i < 4; i++) {
        vec2 uv = vec2(z * ringDensity + float(i) * 0.25, angle * (N * 0.5));
        uv = abs(fract(uv) - 0.5);
        
        float dist = length(uv) - (0.12 + pulseAudio * 0.06);
        dist = abs(dist) + 0.003;
        
        float lineGlow = 0.005 / dist;
        accum += lineGlow;
        
        p = rot(0.785398 + float(i) * 0.2) * p;
        angle = atan(p.y, p.x);
    }
    
    float hue = fract(hueShift + r * 0.4 - t * 0.08);
    vec3 baseCol = hsv2rgb(vec3(hue, 0.8, 1.0));
    
    col = baseCol * accum * glowIntensity * 0.22;
    col *= smoothstep(0.01, 0.25, r);
    col += baseCol * (0.04 / (r + 0.04)) * pulseAudio;
    
    float luma = clamp(dot(col, vec3(0.299, 0.587, 0.114)), 0.0, 1.0);
    gl_FragColor = vec4(col, luma);
}