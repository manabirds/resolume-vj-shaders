/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Neon Plasma Vortex Loop",
  "TYPE": "generator",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "scale", "TYPE": "float", "DEFAULT": 2.5, "MIN": 0.5, "MAX": 6.0 },
    { "NAME": "swirl", "TYPE": "float", "DEFAULT": 2.0, "MIN": 0.0, "MAX": 5.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "contrast", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.5, "MAX": 2.5 },
    { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.2, "MAX": 1.5 }
  ]
}*/
vec3 palette(float t, float shift) {
    vec3 a = vec3(0.5, 0.5, 0.5);
    vec3 b = vec3(0.5, 0.5, 0.5);
    vec3 c = vec3(1.0, 1.0, 1.0);
    vec3 d = vec3(0.0, 0.33, 0.67) + shift;
    return a + b * cos(6.2831853 * (c * t + d));
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * speed, 8.0) * (6.2831853 / 8.0);
    vec2 tCirc = vec2(cos(t), sin(t));
    
    float r = length(uv);
    float a = atan(uv.y, uv.x);
    a += swirl * sin(r * 3.0 - tCirc.x * 1.5) + audioBass * 0.4;
    
    vec2 p = vec2(cos(a), sin(a)) * r * scale;
    
    float v = 0.0;
    for (int i = 1; i <= 4; i++) {
        float fi = float(i);
        p += vec2(sin(p.y * fi + tCirc.x * 2.0), cos(p.x * fi + tCirc.y * 2.0)) * 0.4;
        v += sin(p.x + p.y + fi * 0.7) / fi;
    }
    
    float glow = abs(sin(v * 3.0 + tCirc.y));
    glow = pow(1.0 - glow, 3.0) * glowIntensity;
    
    vec3 col = palette(v * 0.5 + r * 0.3, hueShift);
    col += palette(v + 0.3, hueShift + 0.5) * glow;
    col = pow(col, vec3(contrast));
    col *= smoothstep(1.8, 0.1, r); // soft vignette
    
    gl_FragColor = vec4(col, 1.0);
}
