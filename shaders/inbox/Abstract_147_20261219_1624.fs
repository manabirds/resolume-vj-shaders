/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Dynamic Neon Plasma Vortex Flow",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.75, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uTurbulence", "TYPE": "float", "DEFAULT": 1.4, "MIN": 0.2, "MAX": 3.0 },
    { "NAME": "uZoom", "TYPE": "float", "DEFAULT": 2.2, "MIN": 1.0, "MAX": 6.0 },
    { "NAME": "uSaturation", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "uAudioBass", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
vec3 palette(float t) {
    vec3 a = vec3(0.5, 0.5, 0.5);
    vec3 b = vec3(0.5, 0.5, 0.5);
    vec3 c = vec3(1.0, 1.0, 1.0);
    vec3 d = vec3(0.0 + hueShift, 0.33 + hueShift, 0.67 + hueShift);
    return a + b * cos(6.2831853 * (c * t + d));
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) * 0.78539816;
    vec2 tCircle = vec2(cos(t), sin(t));
    
    float bass = pow(clamp(uAudioBass, 0.0, 1.0), 2.5);
    vec2 p = uv * (uZoom + bass * 0.4);
    
    for (int i = 1; i < 4; i++) {
        float fi = float(i);
        p.x += (0.4 / fi) * sin(fi * 2.3 * p.y + tCircle.x * 2.0 + 0.3 * fi);
        p.y += (0.4 / fi) * cos(fi * 2.1 * p.x + tCircle.y * 2.0 + 0.5 * fi);
    }
    
    float len = length(p);
    float angle = atan(p.y, p.x);
    float v = sin(len * 3.5 * uTurbulence - tCircle.x * 3.0 + sin(angle * 3.0)) * 0.5 + 0.5;
    
    vec3 col = palette(v + len * 0.25);
    col = mix(vec3(dot(col, vec3(0.299, 0.587, 0.114))), col, uSaturation);
    col *= smoothstep(2.5, 0.2, length(uv * 0.7));
    
    gl_FragColor = vec4(clamp(col, 0.0, 1.0), 1.0);
}
