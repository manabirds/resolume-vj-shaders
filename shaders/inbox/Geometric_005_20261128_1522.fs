/*{
  "DESCRIPTION": "Infinite glowing sacred geometry mandala fractal tunnel for Layer 4 main visuals.",
  "CREDIT": "Resolume VJ Shader",
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "symmetry", "TYPE": "float", "DEFAULT": 8.0, "MIN": 3.0, "MAX": 16.0 },
    { "NAME": "fractalDensity", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.5, "MAX": 3.0 },
    { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 1.5, "MIN": 0.2, "MAX": 3.0 },
    { "NAME": "pulse", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "twist", "TYPE": "float", "DEFAULT": 0.4, "MIN": -1.0, "MAX": 1.0 }
  ]
}*/

#ifndef GL_ES
#define saturate(x) clamp(x, 0.0, 1.0)
#endif

vec3 hsv2rgb(vec3 c) {
    vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
    vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
    return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

vec2 rotate2D(vec2 p, float a) {
    float s = sin(a), c = cos(a);
    return vec2(p.x * c - p.y * s, p.x * s + p.y * c);
}

float sdBox(vec3 p, vec3 b) {
    vec3 d = abs(p) - b;
    return min(max(d.x, max(d.y, d.z)), 0.0) + length(max(d, 0.0));
}

void main() {
    vec2 st = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = TIME * speed;
    
    float r = length(st);
    float a = atan(st.y, st.x);
    
    float N = max(3.0, floor(symmetry));
    float segment = 6.28318530718 / N;
    a = mod(a, segment) - segment * 0.5;
    a = abs(a);
    
    vec2 p = vec2(cos(a), sin(a)) * r;
    p = rotate2D(p, r * twist * 3.0 - t * 0.2);

    vec3 ro = vec3(0.0, 0.0, t * 1.5);
    vec3 rd = normalize(vec3(p, 1.0 - r * 0.4));

    vec3 col = vec3(0.0);
    float tMat = 0.0;
    float accGlow = 0.0;

    for (int i = 0; i < 28; i++) {
        vec3 pos = ro + rd * tMat;
        pos.z = mod(pos.z, 2.0) - 1.0;
        
        vec3 q = pos;
        float scale = 1.0;
        for (int j = 0; j < 3; j++) {
            q = abs(q) - vec3(0.28 + pulse * 0.08, 0.28, 0.18);
            q.xy = rotate2D(q.xy, 0.785398 * twist);
            q.yz = rotate2D(q.yz, 0.5 + t * 0.1);
            scale *= 1.35;
            q *= 1.35;
        }

        float d = sdBox(q, vec3(0.14 * fractalDensity)) / scale;
        d = max(d, 0.002);

        accGlow += 0.012 / (d * d + 0.004);
        tMat += max(d * 0.4, 0.035);
    }

    vec3 baseColor = hsv2rgb(vec3(fract(hueShift + r * 0.4 - t * 0.05), 0.75, 1.0));
    col = baseColor * accGlow * glowIntensity * 0.045;
    col = pow(col, vec3(1.15));

    float luma = max(col.r, max(col.g, col.b));
    gl_FragColor = vec4(col, saturate(luma));
}