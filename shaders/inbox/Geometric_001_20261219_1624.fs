/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Infinite Sacred Kaleidoscope Tunnel",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uSegments", "TYPE": "float", "DEFAULT": 8.0, "MIN": 4.0, "MAX": 16.0 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.3, "MAX": 1.8 },
    { "NAME": "uAudioBass", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) * 0.78539816;
    float bass = pow(clamp(uAudioBass, 0.0, 1.0), 2.5);

    float r = length(uv);
    float a = atan(uv.y, uv.x);

    float seg = 6.2831853 / floor(uSegments);
    a = abs(mod(a + t * 0.2, seg) - seg * 0.5);
    vec2 p = vec2(cos(a), sin(a)) * r;

    float z = 1.0 / (r + 0.001) + t * 2.0;
    float zWrap = mod(z, 2.0) - 1.0;
    
    float ringDist = abs(zWrap) - 0.08;
    float spokeDist = abs(p.y - 0.02 * sin(z * 4.0));
    float d = min(ringDist, spokeDist);

    float beams = (0.015 / (abs(d) + 0.02)) * uGlow;
    vec3 c1 = vec3(0.0, 0.8, 1.0);
    vec3 c2 = vec3(1.0, 0.4, 0.0);
    vec3 col = mix(c1, c2, sin(z * 0.5 + hueShift * 6.28318) * 0.5 + 0.5) * beams;
    col += vec3(0.9, 0.7, 1.0) * pow(clamp(1.0 - r * 1.5, 0.0, 1.0), 3.0) * (0.8 + bass * 1.2);

    gl_FragColor = vec4(clamp(col, 0.0, 1.0), 1.0);
}
