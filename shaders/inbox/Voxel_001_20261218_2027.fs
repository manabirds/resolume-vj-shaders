/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 10.0, "MIN": 4.0, "MAX": 22.0 },
    { "NAME": "uWaveHeight", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.2, "MAX": 2.5 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "primaryColor", "TYPE": "color", "DEFAULT": [0.0, 0.85, 1.0, 1.0] }
  ]
}*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * speed, 8.0) * (6.2831853 / 8.0);
    
    vec2 iso = vec2(uv.x * 1.7320508 + uv.y, -uv.x * 1.7320508 + uv.y) * uScale;
    vec2 id = floor(iso);
    vec2 gv = fract(iso) - 0.5;
    
    float wave = sin(length(id * 0.18) * 3.0 - t * 4.0 + dot(id, vec2(0.2, 0.3))) * uWaveHeight;
    wave += pow(clamp(audioBass, 0.0, 1.0), 2.0) * 0.6;
    
    float dTop = abs(gv.x + gv.y);
    float dSideL = abs(gv.x);
    float dSideR = abs(gv.y);
    float edge = min(dTop, min(dSideL, dSideR));
    float edgeLine = smoothstep(0.06, 0.01, edge);
    
    vec3 faceShade = vec3(0.08);
    if (gv.x > 0.0 && gv.y > 0.0) faceShade = vec3(0.22);
    else if (gv.x <= 0.0 && gv.y > 0.0) faceShade = vec3(0.14);
    
    vec3 neonCol = 0.5 + 0.5 * cos(6.28318 * (vec3(0.0, 0.33, 0.67) + hueShift + wave * 0.25));
    neonCol *= primaryColor.rgb;
    
    vec3 col = faceShade + neonCol * edgeLine * (0.8 + 0.4 * wave);
    gl_FragColor = vec4(col, 1.0);
}
