/*{
  "ISFVSN": "2.0",
  "TYPE": "FF_SOURCE",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "iridescence", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "fluidScale", "TYPE": "float", "DEFAULT": 2.5, "MIN": 1.0, "MAX": 6.0 }
  ]
}*/
vec3 hsv2rgb(vec3 c) {
    vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
    vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
    return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = (mod(TIME * speed, 8.0) / 8.0) * 6.2831853;
    vec2 tCirc = vec2(cos(t), sin(t));
    
    vec2 p = uv * fluidScale;
    float h = sin(p.x + tCirc.x) * cos(p.y + tCirc.y) + sin(p.x * 2.0 - tCirc.y);
    
    vec2 eps = vec2(0.01, 0.0);
    float hx = sin((p.x + eps.x) + tCirc.x) * cos(p.y + tCirc.y) - h;
    float hy = sin(p.x + tCirc.x) * cos((p.y + eps.x) + tCirc.y) - h;
    
    vec3 N = normalize(vec3(-hx, -hy, 0.1));
    vec3 R = reflect(vec3(0.0, 0.0, -1.0), N);
    
    float fresnel = pow(1.0 - max(dot(vec3(0.0, 0.0, 1.0), N), 0.0), 3.0);
    vec3 rainbow = hsv2rgb(vec3(R.z * iridescence + t * 0.1, 0.8, 1.0));
    
    vec3 chrome = vec3(0.8) + rainbow * fresnel * 2.0;
    gl_FragColor = vec4(chrome, 1.0);
}
