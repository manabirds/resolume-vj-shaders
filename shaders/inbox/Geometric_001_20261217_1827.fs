/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Sacred geometry kaleidoscopic glowing mandala",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "scale", "TYPE": "float", "DEFAULT": 3.0, "MIN": 1.0, "MAX": 8.0 },
    { "NAME": "symmetry", "TYPE": "float", "DEFAULT": 8.0, "MIN": 3.0, "MAX": 12.0 },
    { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * speed, 8.0) * (6.2831853 / 8.0);
    float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * audioBass;
    
    float r = length(uv);
    float a = atan(uv.y, uv.x);
    float seg = 6.2831853 / symmetry;
    a = mod(a, seg) - seg * 0.5;
    a = abs(a);
    
    vec2 p = vec2(cos(a), sin(a)) * r * scale;
    vec3 col = vec3(0.0);
    
    for (int i = 0; i < 4; i++) {
        p = abs(p) - 0.35;
        float ang = 0.5 + 0.2 * sin(t + float(i));
        mat2 rot = mat2(cos(ang), -sin(ang), sin(ang), cos(ang));
        p = rot * p;
        
        float d = abs(length(p) - 0.25);
        float lineGlow = exp(-d * 30.0);
        vec3 ringCol = 0.5 + 0.5 * cos(vec3(0.0, 1.5, 3.0) + float(i) * 0.8 + t + hueShift * 6.28318);
        col += ringCol * lineGlow * (0.8 + beat * 0.5);
    }
    
    col *= glowIntensity;
    col = col / (col + vec3(1.0));
    gl_FragColor = vec4(col, 1.0);
}
