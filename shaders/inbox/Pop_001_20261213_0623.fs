/*{
  "ISFVSN": "2.0",
  "TYPE": "FF_SOURCE",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "heartSize", "TYPE": "float", "DEFAULT": 0.35, "MIN": 0.1, "MAX": 0.8 },
    { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.2, "MAX": 1.5 }
  ]
}*/
float heartSDF(vec2 p) {
    p.x = abs(p.x);
    if (p.y + p.x > 1.0) return sqrt(pow(p.x - 0.5, 2.0) + pow(p.y - 0.5, 2.0)) - 0.7071;
    return max(p.x + p.y - 1.0, -p.y - 0.5);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = (mod(TIME * speed, 8.0) / 8.0) * 6.2831853;
    
    vec2 p = uv / heartSize;
    p.y -= 0.1 + sin(t) * 0.05;
    p.y -= sqrt(abs(p.x)) * 0.5;
    
    float d = length(p) - 0.5;
    float fill = smoothstep(0.01, -0.01, d);
    
    vec3 N = normalize(vec3(p, 0.5));
    vec3 L = normalize(vec3(cos(t), 0.8, sin(t)));
    float spec = pow(max(dot(reflect(-L, N), vec3(0.0, 0.0, 1.0)), 0.0), 8.0);
    
    vec3 candyCol = vec3(1.0, 0.3, 0.6) + spec * 0.8;
    vec3 glowCol = vec3(1.0, 0.6, 0.8) * (glowIntensity / (abs(d) + 0.1)) * 0.2;
    
    vec3 col = candyCol * fill + glowCol;
    gl_FragColor = vec4(col, 1.0);
}
