/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Chladni 2D Resonance Standing-Wave Filaments [Layer3 / Blend: Add or Screen]",
  "TYPE": "generator",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uModeN", "TYPE": "float", "DEFAULT": 3.0, "MIN": 1.0, "MAX": 12.0 },
    { "NAME": "uModeM", "TYPE": "float", "DEFAULT": 5.0, "MIN": 1.0, "MAX": 12.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 3.0 },
    { "NAME": "uLineWidth", "TYPE": "float", "DEFAULT": 0.03, "MIN": 0.005, "MAX": 0.1 },
    { "NAME": "uAudioSub", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
#define PI 3.14159265359

float chladni(vec2 p, float a, float b, float n, float m) {
    return a * sin(n * PI * p.x) * sin(m * PI * p.y) + b * sin(m * PI * p.x) * sin(n * PI * p.y);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) * 0.78539816;
    float sub = pow(clamp(uAudioSub + audioBass, 0.0, 1.0), 2.5);
    
    vec2 p = uv * uScale;
    float a = cos(t);
    float b = sin(t);
    
    float n = uModeN;
    float m = uModeM;
    
    float val = chladni(p, a, b, n, m);
    vec2 eps = vec2(0.002, 0.0);
    float dx = (chladni(p + eps.xy, a, b, n, m) - chladni(p - eps.xy, a, b, n, m)) / (2.0 * eps.x);
    float dy = (chladni(p + eps.yx, a, b, n, m) - chladni(p - eps.yx, a, b, n, m)) / (2.0 * eps.x);
    float grad = max(length(vec2(dx, dy)), 0.0001);
    
    float dist = abs(val) / grad;
    float line = smoothstep(uLineWidth, 0.001, dist);
    
    vec3 cyan = vec3(0.0, 0.9, 1.0);
    vec3 amber = vec3(1.0, 0.7, 0.2);
    vec3 col = mix(cyan, amber, clamp(length(p) * 0.8, 0.0, 1.0)) * line;
    col += vec3(1.0) * pow(line, 4.0) * (1.0 + sub * 2.0);
    
    float luma = max(col.r, max(col.g, col.b));
    float alpha = clamp(luma * 1.3, 0.0, 1.0);
    
    gl_FragColor = vec4(col, alpha);
}
