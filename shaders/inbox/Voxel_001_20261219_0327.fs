/*{
  "ISFVSN": "2.0",
  "TYPE": "SOURCE",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 10.0, "MIN": 4.0, "MAX": 24.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "waveHeight", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.2, "MAX": 3.0 },
    { "NAME": "edgeGlow", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.1, "MAX": 1.5 },
    { "NAME": "primaryColor", "TYPE": "color", "DEFAULT": [0.0, 0.95, 1.0, 1.0] },
    { "NAME": "secondaryColor", "TYPE": "color", "DEFAULT": [1.0, 0.15, 0.6, 1.0] }
  ]
}*/
vec2 isoProject(vec2 pos) {
    return vec2(pos.x - pos.y, (pos.x + pos.y) * 0.5);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = (mod(TIME * speed, 8.0) / 8.0) * 6.2831853;
    vec2 circleTime = vec2(cos(t), sin(t));
    
    vec2 gridUV = uv * uScale;
    gridUV.y *= 1.1547;
    gridUV.x += step(1.0, mod(gridUV.y, 2.0)) * 0.5;
    
    vec2 id = floor(gridUV);
    vec2 gv = fract(gridUV) - 0.5;
    
    float distFromCenter = length(id / uScale);
    float wave = sin(distFromCenter * 3.0 - circleTime.x * 6.283) * waveHeight;
    wave += cos(id.x * 0.4 + circleTime.y * 3.14) * 0.5;
    wave += audioBass * 1.5;
    
    float edge = max(abs(gv.x), abs(gv.y));
    float line = smoothstep(0.48, 0.43, edge) - smoothstep(0.43, 0.38, edge);
    float topFace = step(gv.y, -gv.x * 0.577) * step(gv.y, gv.x * 0.577);
    float leftFace = step(gv.x, 0.0) * (1.0 - topFace);
    float rightFace = step(0.0, gv.x) * (1.0 - topFace);
    
    vec3 shade = vec3(0.05);
    shade += topFace * vec3(0.35);
    shade += leftFace * vec3(0.15);
    shade += rightFace * vec3(0.08);
    
    float mixFactor = 0.5 + 0.5 * sin(id.x * 0.2 + id.y * 0.3 + hueShift * 6.28);
    vec3 baseCol = mix(primaryColor.rgb, secondaryColor.rgb, mixFactor);
    
    vec3 col = shade * baseCol;
    col += baseCol * line * edgeGlow * (1.2 + wave * 0.3);
    col += baseCol * exp(-edge * 6.0) * 0.2;
    
    col *= smoothstep(2.5, 0.2, distFromCenter);
    gl_FragColor = vec4(clamp(col, 0.0, 1.0), 1.0);
}
