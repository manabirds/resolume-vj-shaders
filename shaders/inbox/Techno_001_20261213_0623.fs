/*{
  "ISFVSN": "2.0",
  "TYPE": "FF_SOURCE",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "gateWidth", "TYPE": "float", "DEFAULT": 0.4, "MIN": 0.1, "MAX": 0.8 },
    { "NAME": "metallic", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "laserColor", "TYPE": "color", "DEFAULT": [1.0, 0.05, 0.0, 1.0] }
  ]
}*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = (mod(TIME * speed, 8.0) / 8.0) * 6.2831853;
    
    float gatePos = abs(uv.x) - gateWidth - sin(t) * 0.1;
    float metalFace = smoothstep(0.0, 0.01, gatePos);
    
    vec3 N = normalize(vec3(uv.x, uv.y, 0.3));
    vec3 L = normalize(vec3(cos(t), sin(t), 0.8));
    float spec = pow(max(dot(reflect(-L, N), vec3(0.0, 0.0, 1.0)), 0.0), 32.0) * metallic;
    
    vec3 metalCol = vec3(0.15, 0.15, 0.18) + spec;
    
    float laser = smoothstep(0.01, 0.0, abs(uv.y - sin(uv.x * 10.0 + t) * 0.1));
    vec3 col = metalCol * metalFace + laserColor.rgb * laser * 2.0;
    
    gl_FragColor = vec4(col, 1.0);
}
