/*{
  "ISFVSN": "2.0",
  "TYPE": "generator",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "gateSize", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 2.0 },
    { "NAME": "bloom", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.2, "MAX": 1.5 }
  ]
}*/
vec3 hsv(float h, float s, float v) {
    return mix(vec3(1.0), clamp(abs(mod(h*6.0+vec3(0,4,2),6.0)-3.0)-1.0, 0.0, 1.0), s) * v;
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    uv = abs(uv);
    float r = length(uv);
    float z = 0.4 / (r + 0.05);
    
    float loopT = mod(TIME * speed, 8.0) / 8.0;
    float zPos = z + loopT * 4.0;
    float gateIdx = floor(mod(zPos, 8.0));
    float cellZ = fract(zPos);
    
    vec2 tunnelUV = uv * z;
    float shape = max(tunnelUV.x, tunnelUV.y) / gateSize;
    float line = abs(shape - 0.5);
    float gateGlow = 0.015 / (line + 0.002);
    
    float pulse = pow(0.5 + 0.5 * cos(phase * 6.2831853), 3.0) * (1.0 + audioBass);
    vec3 baseCol = hsv(fract(hueShift + gateIdx * 0.1), 0.9, 1.0);
    
    vec3 col = baseCol * gateGlow * bloom * (0.8 + 0.5 * pulse);
    col *= smoothstep(0.0, 0.2, r); 
    col = mix(vec3(0.0), col, clamp(1.0 - z * 0.08, 0.0, 1.0));
    
    gl_FragColor = vec4(clamp(col, 0.0, 1.0), 1.0);
}
