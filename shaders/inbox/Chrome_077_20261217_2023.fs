/*{
  "ISFVSN": "2.0",
  "TYPE": "FF_SOURCE",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uDetail", "TYPE": "float", "DEFAULT": 3.0, "MIN": 1.0, "MAX": 6.0 },
    { "NAME": "uDistortion", "TYPE": "float", "DEFAULT": 1.5, "MIN": 0.2, "MAX": 4.0 },
    { "NAME": "uIridescence", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
float heightField(vec2 p, float t) {
    vec2 tVec = vec2(cos(t), sin(t));
    float h = sin(p.x * 2.0 + tVec.x);
    h += cos(p.y * 3.0 + tVec.y) * 0.5;
    h += sin((p.x + p.y) * 2.5 - t) * 0.25;
    return h;
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) / 8.0 * 6.2831853;
    float audio = pow(clamp(uAudioMid + audioMed, 0.0, 1.0), 2.5);
    
    vec2 st = uv * uDetail;
    float eps = 0.01;
    float h = heightField(st, t);
    float hX = heightField(st + vec2(eps, 0.0), t);
    float hY = heightField(st + vec2(0.0, eps), t);
    
    vec3 normal = normalize(vec3((h - hX) / eps * uDistortion, (h - hY) / eps * uDistortion, 1.0));
    vec3 view = vec3(0.0, 0.0, 1.0);
    vec3 ref = reflect(-view, normal);
    
    vec3 silver = vec3(dot(ref, vec3(0.3, 0.5, 0.8)) * 0.5 + 0.5);
    vec3 rainbow = 0.5 + 0.5 * cos(ref.z * 10.0 + vec3(0.0, 2.0, 4.0));
    
    vec3 col = mix(silver, rainbow, uIridescence);
    float fresnel = pow(1.0 - max(dot(view, normal), 0.0), 4.0);
    col += vec3(1.0) * fresnel * (1.0 + audio);
    
    gl_FragColor = vec4(col, 1.0);
}
