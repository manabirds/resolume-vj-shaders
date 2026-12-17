/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "symmetry", "TYPE": "float", "DEFAULT": 8.0, "MIN": 3.0, "MAX": 16.0 },
    { "NAME": "depthScale", "TYPE": "float", "DEFAULT": 1.4, "MIN": 0.5, "MAX": 3.0 },
    { "NAME": "ringDensity", "TYPE": "float", "DEFAULT": 12.0, "MIN": 4.0, "MAX": 24.0 },
    { "NAME": "coreGlow", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.3, "MAX": 1.5 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "palette", "TYPE": "color", "DEFAULT": [0.0, 0.85, 1.0, 1.0] }
  ]
}*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * speed, 8.0) * (6.2831853 / 8.0);
    float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * (0.2 + 0.8 * audioBass);
    
    float r = length(uv);
    float a = atan(uv.y, uv.x);
    
    // Fold space into sacred rotational symmetry
    float sector = 6.2831853 / symmetry;
    float foldedA = abs(mod(a + t * 0.3, sector) - 0.5 * sector);
    vec2 p = vec2(cos(foldedA), sin(foldedA)) * r;
    
    // Log-polar infinite zoom tunnel
    float logR = log(r + 0.001) * depthScale - t * 0.5;
    float rings = abs(sin(logR * ringDensity + foldedA * symmetry * 0.5));
    float wire = smoothstep(0.08, 0.02, rings);
    
    // Geometric polygon petals
    float poly = abs(p.x * 1.73205 + p.y) - 0.25 * (1.0 + beat * 0.2);
    float polyGlow = exp(-abs(poly) * 16.0);
    
    // Intricate center mandala structure
    float star = abs(sin(r * 22.0 - t * 2.0 + sin(foldedA * 5.0) * 1.5));
    float starLine = smoothstep(0.12, 0.01, star);
    
    float intensity = wire * 0.7 + polyGlow * 0.8 + starLine * 0.6;
    vec3 baseColor = palette.rgb;
    vec3 cA = vec3(0.5, 0.5, 0.5);
    vec3 cB = vec3(0.5, 0.5, 0.5);
    vec3 cC = vec3(1.0, 1.0, 1.0);
    vec3 cD = vec3(0.0, 0.33, 0.67) + hueShift;
    vec3 specCol = cA + cB * cos(6.2831853 * (cC * (logR + t * 0.1) + cD));
    
    vec3 col = mix(baseColor, specCol, 0.5) * intensity * coreGlow;
    col += exp(-r * 6.0) * baseColor * 1.5 * (1.0 + beat);
    
    gl_FragColor = vec4(clamp(col, 0.0, 1.0), 1.0);
}
