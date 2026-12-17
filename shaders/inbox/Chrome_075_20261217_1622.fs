/*{
  "ISFVSN": "2.0",
  "TYPE": "FF_SOURCE",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 3.0, "MIN": 1.0, "MAX": 8.0 },
    { "NAME": "uIridescence", "TYPE": "float", "DEFAULT": 1.5, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
float mapHeight(vec2 p, float t) {
    vec2 tC = vec2(cos(t), sin(t));
    float h = sin(p.x * 2.0 + tC.x) * cos(p.y * 2.0 + tC.y);
    h += 0.5 * sin(p.x * 4.0 - tC.y * 2.0);
    return h;
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = (mod(TIME * uSpeed, 8.0) / 8.0) * 6.2831853;
    
    vec2 p = uv * uScale;
    float e = 0.01;
    float h = mapHeight(p, t);
    float hX = mapHeight(p + vec2(e, 0.0), t);
    float hY = mapHeight(p + vec2(0.0, e), t);
    
    vec3 N = normalize(vec3((h - hX) / e, (h - hY) / e, 1.5));
    vec3 V = vec3(0.0, 0.0, 1.0);
    vec3 R = reflect(-V, N);
    
    float fresnel = pow(1.0 - max(0.0, dot(N, V)), 2.5);
    vec3 chrome = vec3(0.8) + vec3(0.2) * sin(R.x * 5.0 + R.y * 5.0);
    vec3 rainbow = 0.5 + 0.5 * cos(vec3(0.0, 2.0, 4.0) + R.z * 10.0 * uIridescence + hueShift * 6.28);
    
    vec3 finalCol = mix(chrome, rainbow, fresnel);
    gl_FragColor = vec4(finalCol, 1.0);
}
