/*{
  "ISFVSN": "2.0",
  "TYPE": "generator",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "gridScale", "TYPE": "float", "DEFAULT": 6.0, "MIN": 2.0, "MAX": 12.0 }
  ]
}*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float loopT = mod(TIME * speed, 8.0) / 8.0;
    float ang = loopT * 6.2831853;
    
    vec2 grid = uv * gridScale;
    vec2 id = floor(grid);
    vec2 gUv = fract(grid) - 0.5;
    
    float h = sin(ang + (id.x + id.y) * 0.5) * 0.5 + 0.5;
    float cube = 1.0 - smoothstep(0.3 + h * 0.1, 0.35 + h * 0.1, max(abs(gUv.x), abs(gUv.y)));
    
    vec3 topCol = mix(vec3(0.0, 0.9, 1.0), vec3(1.0, 0.0, 0.8), hueShift);
    vec3 sideCol = topCol * 0.4;
    
    vec3 col = mix(sideCol, topCol, h) * cube;
    float edge = smoothstep(0.02, 0.0, abs(max(abs(gUv.x), abs(gUv.y)) - (0.3 + h * 0.1)));
    col += vec3(1.0) * edge * cube * (1.0 + audioBass);
    
    gl_FragColor = vec4(clamp(col, 0.0, 1.0), 1.0);
}
