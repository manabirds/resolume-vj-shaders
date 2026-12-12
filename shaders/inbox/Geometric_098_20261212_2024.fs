/*{
  "ISFVSN": "2.0",
  "TYPE": "generator",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "symmetryFold", "TYPE": "float", "DEFAULT": 12.0, "MIN": 6.0, "MAX": 24.0 },
    { "NAME": "ringDensity", "TYPE": "float", "DEFAULT": 8.0, "MIN": 3.0, "MAX": 16.0 },
    { "NAME": "lineThickness", "TYPE": "float", "DEFAULT": 0.02, "MIN": 0.005, "MAX": 0.06 },
    { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "primaryColor", "TYPE": "color", "DEFAULT": [0.2, 0.8, 1.0, 1.0] },
    { "NAME": "secondaryColor", "TYPE": "color", "DEFAULT": [1.0, 0.8, 0.2, 1.0] }
  ]
}*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float loopT = mod(TIME * speed, 8.0) * (6.2831853 / 8.0);
    float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * (0.3 + 0.7 * audioBass);
    
    float r = length(uv);
    float a = atan(uv.y, uv.x);
    
    // Kaleidoscope Angular Fold
    float fold = 6.2831853 / symmetryFold;
    a = mod(a + loopT * 0.3, fold) - fold * 0.5;
    vec2 p = vec2(cos(a), sin(a)) * r;
    
    // Concentric Fractal Pattern
    float pattern = 0.0;
    for (int i = 1; i <= 4; i++) {
        float fi = float(i);
        vec2 fp = p * (fi * 1.6);
        fp = abs(fract(fp - 0.5) - 0.5);
        float dCircle = abs(length(fp) - 0.25 * fi) - lineThickness;
        pattern += smoothstep(0.015, 0.0, dCircle) / fi;
    }
    
    float rings = abs(sin(r * ringDensity - loopT * 2.0 + beat * 2.0)) - 0.1;
    float ringGlow = smoothstep(0.08, 0.0, rings);
    
    vec3 colA = primaryColor.rgb;
    vec3 colB = secondaryColor.rgb;
    vec3 cMixed = mix(colA, colB, sin(r * 5.0 - loopT) * 0.5 + 0.5);
    
    vec3 col = cMixed * (pattern * 2.0 + ringGlow * 1.5) * glowIntensity;
    col += colA * (0.02 / (r + 0.05)) * (1.0 + beat);
    
    if (hueShift > 0.001) {
        float ang = hueShift * 6.2831853;
        mat3 rot = mat3(0.299, 0.587, 0.114, 0.299, 0.587, 0.114, 0.299, 0.587, 0.114) +
                   mat3(0.701, -0.587, -0.114, -0.299, 0.413, -0.114, -0.300, -0.588, 0.886) * cos(ang) +
                   mat3(-0.168, -0.330, 0.497, -0.328, 0.035, 0.292, 1.250, -1.050, -0.203) * sin(ang);
        col = clamp(rot * col, 0.0, 2.0);
    }
    
    gl_FragColor = vec4(col, 1.0);
}
