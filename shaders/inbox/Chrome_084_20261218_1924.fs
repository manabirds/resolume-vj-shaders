/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 2.2, "MIN": 1.0, "MAX": 5.0 },
    { "NAME": "uGloss", "TYPE": "float", "DEFAULT": 1.4, "MIN": 0.5, "MAX": 3.0 },
    { "NAME": "uIridescence", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
float fbm(vec2 p, vec2 c) {
    float v = 0.0;
    v += 0.5 * sin(p.x * 2.1 + c.x + sin(p.y * 1.7 + c.y));
    v += 0.25 * sin(p.y * 3.8 - c.x * 1.3 + cos(p.x * 3.2 - c.y));
    v += 0.125 * sin((p.x + p.y) * 4.9 + c.y * 1.7);
    return v;
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) * 0.78539816;
    vec2 c = vec2(cos(t), sin(t)) * 1.5;
    
    vec2 p = uv * uScale;
    float bass = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
    p += bass * 0.15 * vec2(sin(p.y * 4.0 + t), cos(p.x * 4.0 + t));
    
    float eps = 0.01;
    float h = fbm(p, c);
    float hx = fbm(p + vec2(eps, 0.0), c);
    float hy = fbm(p + vec2(0.0, eps), c);
    vec3 n = normalize(vec3((h - hx) / eps, (h - hy) / eps, 0.28));
    
    vec3 view = vec3(0.0, 0.0, 1.0);
    vec3 ref = reflect(-view, n);
    
    vec3 light = normalize(vec3(cos(t * 1.5), sin(t * 1.5), 0.8));
    float spec = pow(max(dot(ref, light), 0.0), 32.0 * uGloss);
    float fresnel = pow(1.0 - max(dot(n, view), 0.0), 3.0);
    
    vec3 irid = 0.5 + 0.5 * cos(6.2831853 * (ref.y * 1.2 + vec3(0.0, 0.33, 0.67)) + t);
    vec3 chrome = vec3(0.85, 0.88, 0.92) * (0.3 + 0.7 * (ref.y * 0.5 + 0.5));
    chrome += irid * fresnel * uIridescence;
    chrome += vec3(1.0) * spec * 2.2;
    
    chrome *= smoothstep(-0.4, 0.1, h);
    chrome = (chrome * (2.51 * chrome + 0.03)) / (chrome * (2.43 * chrome + 0.59) + 0.14);
    
    gl_FragColor = vec4(chrome, 1.0);
}
