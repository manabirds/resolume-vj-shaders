/*{
  "ISFVSN": "2.0",
  "TYPE": "FF_SOURCE",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.3, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "symmetry", "TYPE": "float", "DEFAULT": 8.0, "MIN": 3.0, "MAX": 16.0 },
    { "NAME": "tunnelDepth", "TYPE": "float", "DEFAULT": 2.0, "MIN": 0.5, "MAX": 5.0 },
    { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "lineThickness", "TYPE": "float", "DEFAULT": 0.02, "MIN": 0.005, "MAX": 0.08 }
  ]
}*/
vec3 hsv2rgb(vec3 c) {
    vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
    vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
    return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float loopProgress = mod(TIME * speed, 8.0) / 8.0;
    float t = loopProgress * 6.2831853;
    float r = length(uv);
    float a = atan(uv.y, uv.x);

    float symA = mod(a, 6.2831853 / symmetry) - (3.14159265 / symmetry);
    vec2 symUV = vec2(cos(symA), sin(symA)) * r;

    float z = tunnelDepth / (r + 0.05) + t;
    float modZ = mod(z, 1.0);
    
    float mandalaPattern = abs(sin(symUV.x * 20.0 + modZ * 6.28)) * abs(cos(symUV.y * 20.0));
    float lines = smoothstep(lineThickness, 0.0, abs(mandalaPattern - 0.3));
    
    float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * audioBass;
    vec3 color = hsv2rgb(vec3(fract(hueShift + z * 0.1), 0.8, 1.0));
    
    vec3 finalCol = color * (lines * 1.5 + (glowIntensity / (r + 0.1)) * 0.2) * (1.0 + beat);
    gl_FragColor = vec4(finalCol, 1.0);
}
