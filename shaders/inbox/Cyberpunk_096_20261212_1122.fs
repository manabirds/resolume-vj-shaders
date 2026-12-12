/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "tunnelDepth", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.5, "MAX": 3.0 },
    { "NAME": "gateWidth", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "bloomIntensity", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.3, "MAX": 2.0 },
    { "NAME": "cyanColor", "TYPE": "color", "DEFAULT": [0.0, 0.9, 1.0, 1.0] },
    { "NAME": "magentaColor", "TYPE": "color", "DEFAULT": [1.0, 0.0, 0.6, 1.0] }
  ]
}*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * speed, 8.0) / 8.0 * 6.2831853;
    
    float r = length(uv);
    float z = 1.0 / (r + 0.01) * tunnelDepth + t * 0.636;
    float zIdx = floor(z);
    float zFrac = fract(z);
    
    float a = atan(uv.y, uv.x);
    float hex = abs(cos(a * 3.0));
    
    float gate = smoothstep(0.08, 0.0, abs(r - (0.3 + hex * 0.1 * gateWidth)));
    float ring = smoothstep(0.1, 0.0, abs(zFrac - 0.5));
    
    vec3 c1 = cyanColor.rgb;
    vec3 c2 = magentaColor.rgb;
    vec3 gateCol = mix(c1, c2, sin(zIdx * 0.5 + hueShift * 6.28) * 0.5 + 0.5);
    
    vec3 col = gateCol * (gate + ring * 1.5) * bloomIntensity;
    col += gateCol * 0.02 / (abs(uv.y) + 0.02) * bloomIntensity;
    col *= (1.0 + audioBass * pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0));
    
    gl_FragColor = vec4(clamp(col, 0.0, 1.0), 1.0);
}
