/*{
  "ISFVSN": "2.0",
  "TYPE": "generator",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "twist", "TYPE": "float", "DEFAULT": 2.2, "MIN": 0.5, "MAX": 5.0 },
    { "NAME": "warpStrength", "TYPE": "float", "DEFAULT": 1.4, "MIN": 0.2, "MAX": 3.0 },
    { "NAME": "saturation", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
vec3 rgb2hsv(vec3 c) {
    vec4 K = vec4(0.0, -1.0 / 3.0, 2.0 / 3.0, -1.0);
    vec4 p = mix(vec4(c.bg, K.wz), vec4(c.gb, K.xy), step(c.b, c.g));
    vec4 q = mix(vec4(p.xyw, c.r), vec4(c.r, p.yzx), step(p.x, c.r));
    float d = q.x - min(q.w, q.y);
    return vec3(abs(q.z + (q.w - q.y) / (6.0 * d + 1e-10)), d / (q.x + 1e-10), q.x);
}

vec3 hsv2rgb(vec3 c) {
    vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
    vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
    return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float loopT = mod(TIME * speed, 8.0) * (6.2831853 / 8.0);
    vec2 tCircle = vec2(cos(loopT), sin(loopT));
    float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * (0.2 + 0.8 * audioBass);
    
    float r = length(uv);
    float a = atan(uv.y, uv.x) + twist * r + beat * 0.4;
    
    vec2 p = vec2(cos(a), sin(a)) * r;
    vec2 w1 = vec2(sin(p.y * 3.0 + tCircle.x * 2.0), cos(p.x * 3.0 + tCircle.y * 2.0)) * warpStrength;
    vec2 w2 = vec2(sin((p.x + w1.x) * 4.0 - tCircle.y), cos((p.y + w1.y) * 4.0 + tCircle.x));
    
    float plasma1 = sin(w2.x * 5.0 + tCircle.x);
    float plasma2 = cos(w2.y * 5.0 + tCircle.y + r * 6.0);
    float plasma3 = sin((w2.x + w2.y) * 4.0 - beat * 2.0);
    
    vec3 col;
    col.r = 0.5 + 0.5 * sin(plasma1 * 3.0 + 0.0);
    col.g = 0.5 + 0.5 * sin(plasma2 * 3.0 + 2.094);
    col.b = 0.5 + 0.5 * sin(plasma3 * 3.0 + 4.188);
    
    float edgeGlow = pow(clamp(1.0 - r * 0.7, 0.0, 1.0), 1.5);
    col = pow(col, vec3(1.3)) * 1.6 * glowIntensity * edgeGlow;
    col += vec3(0.8, 0.2, 1.0) * pow(abs(plasma1 * plasma2), 3.0) * (1.0 + beat * 2.0);
    
    vec3 hsv = rgb2hsv(col);
    hsv.y = clamp(hsv.y * saturation, 0.0, 1.0);
    hsv.x = fract(hsv.x + hueShift);
    col = hsv2rgb(hsv);
    
    gl_FragColor = vec4(col, 1.0);
}
