/*{
  "ISFVSN": "2.0",
  "TYPE": "generator",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "shininess", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 2.0 }
  ]
}*/
float heightMap(vec2 p, float t) {
    vec2 tC = vec2(cos(t), sin(t));
    float h = sin(p.x * 3.0 + tC.x) * cos(p.y * 3.0 + tC.y);
    h += 0.5 * sin(p.x * 6.0 - tC.y * 2.0) * cos(p.y * 6.0 + tC.x * 2.0);
    return h;
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float loopT = mod(TIME * speed, 8.0) / 8.0;
    float ang = loopT * 6.2831853;
    
    vec2 e = vec2(0.01, 0.0);
    float h = heightMap(uv, ang);
    float hx = heightMap(uv + e.xy, ang) - h;
    float hy = heightMap(uv + e.yx, ang) - h;
    
    vec3 N = normalize(vec3(-hx / e.x, -hy / e.x, 1.0));
    vec3 L = normalize(vec3(sin(ang), cos(ang), 0.8));
    vec3 V = vec3(0.0, 0.0, 1.0);
    vec3 R = reflect(-L, N);
    
    float spec = pow(max(dot(R, V), 0.0), 16.0 * shininess);
    float fresnel = pow(1.0 - max(dot(N, V), 0.0), 3.0);
    
    vec3 rainbow = 0.5 + 0.5 * cos(6.28318 * (N.z * 0.5 + hueShift + vec3(0.0, 0.33, 0.67)));
    vec3 col = vec3(0.1) + rainbow * fresnel + vec3(1.0) * spec * (1.0 + audioMed);
    
    gl_FragColor = vec4(clamp(col, 0.0, 1.0), 1.0);
}
