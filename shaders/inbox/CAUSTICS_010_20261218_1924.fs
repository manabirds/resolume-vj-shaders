/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 5.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 3.5, "MIN": 1.0, "MAX": 10.0 },
    { "NAME": "uWarp", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uDispersion", "TYPE": "float", "DEFAULT": 0.03, "MIN": 0.0, "MAX": 0.15 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.4, "MIN": 0.5, "MAX": 3.0 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
float causticChannel(vec2 p, vec2 c, float kick) {
    vec2 p1 = p;
    for(int i = 1; i <= 3; i++) {
        float fi = float(i);
        p1 += vec2(sin(p1.y * 1.4 * fi + c.x + float(i)), cos(p1.x * 1.4 * fi + c.y + float(i))) * 0.35;
    }
    float d = sin(p1.x * 2.0 + kick) * cos(p1.y * 2.0 - kick);
    return pow(0.08 / (abs(d) + 0.04), 1.3);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) * 0.78539816;
    vec2 c = vec2(cos(t), sin(t)) * uWarp;
    float kick = pow(clamp(uAudioLow, 0.0, 1.0), 2.5) * 1.5;
    
    vec2 p = uv * uScale;
    vec2 dir = normalize(uv + 0.0001);
    
    float cr = causticChannel(p - dir * uDispersion * (1.0 + kick), c, kick);
    float cg = causticChannel(p, c, kick);
    float cb = causticChannel(p + dir * uDispersion * (1.0 + kick), c, kick);
    
    vec3 col = vec3(cr, cg, cb) * uGlow;
    col += vec3(0.05, 0.12, 0.25);
    col = (col * (2.51 * col + 0.03)) / (col * (2.43 * col + 0.59) + 0.14);
    
    gl_FragColor = vec4(col, 1.0);
}
