/*{
  "ISFVSN": "2.0",
  "TYPE": "FF_SOURCE",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "gateDensity", "TYPE": "float", "DEFAULT": 4.0, "MIN": 1.0, "MAX": 8.0 },
    { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "primaryColor", "TYPE": "color", "DEFAULT": [0.0, 1.0, 0.9, 1.0] },
    { "NAME": "secondaryColor", "TYPE": "color", "DEFAULT": [1.0, 0.0, 0.6, 1.0] }
  ]
}*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float z = 1.0 / (abs(uv.y) + 0.05);
    float x = uv.x * z;
    
    float t = mod(TIME * speed, 8.0);
    float posZ = z * gateDensity - t * 4.0;
    float gateZ = abs(fract(posZ) - 0.5);
    
    float rect = max(abs(x) - 1.5, abs(uv.y * z) - 1.0);
    float edge = smoothstep(0.1, 0.0, abs(rect) + gateZ * 0.2);
    
    float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * audioBass;
    vec3 color = mix(primaryColor.rgb, secondaryColor.rgb, sin(z * 0.5 + t) * 0.5 + 0.5);
    
    vec3 finalCol = color * (edge * 2.0 + (glowIntensity / (abs(rect) + 0.05)) * 0.15) * (1.0 + beat);
    finalCol *= clamp(z * 0.2, 0.0, 1.0);
    
    gl_FragColor = vec4(finalCol, 1.0);
}
