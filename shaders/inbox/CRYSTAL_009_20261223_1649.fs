/*{
  "ISFVSN": "2.0",
  "TYPE": "SOURCE",
  "DESCRIPTION": "[Layer4 / Main Visual] Prismatic faceted crystal refraction and diamond sparkles",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 2.5 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 4.0, "MIN": 1.5, "MAX": 10.0 },
    { "NAME": "uDispersion", "TYPE": "float", "DEFAULT": 0.04, "MIN": 0.0, "MAX": 0.15 },
    { "NAME": "uSparkle", "TYPE": "float", "DEFAULT": 1.4, "MIN": 0.3, "MAX": 3.0 },
    { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) / 8.0 * 6.2831853;
    vec2 tCircle = vec2(cos(t), sin(t));
    
    vec2 p = uv * uScale;
    p += tCircle * 0.5;
    
    vec2 g = fract(p) - 0.5;
    float d = length(g);
    
    float audioBoost = pow(clamp(uAudioHigh, 0.0, 1.0), 2.5);
    float sparkle = pow(1.0 - smoothstep(0.0, 0.5, d), 3.0) * (uSparkle + audioBoost * 2.0);
    
    vec3 col = vec3(0.0);
    col.r += sin(d * 10.0 - tCircle.x + uDispersion) * sparkle;
    col.g += sin(d * 10.0 - tCircle.x) * sparkle;
    col.b += sin(d * 10.0 - tCircle.x - uDispersion) * sparkle;
    
    col += vec3(0.1, 0.4, 0.9) * (1.0 - smoothstep(0.0, 0.8, d));
    
    gl_FragColor = vec4(col, 1.0);
}
