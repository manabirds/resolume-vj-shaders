/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "High-saturation psychedelic neon plasma vortex loop",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "vortexArms", "TYPE": "float", "DEFAULT": 5.0, "MIN": 2.0, "MAX": 10.0 },
    { "NAME": "swirlTwist", "TYPE": "float", "DEFAULT": 3.0, "MIN": 0.5, "MAX": 8.0 },
    { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "colorSpread", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.5, "MAX": 3.0 }
  ]
}*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float r = length(uv);
    float a = atan(uv.y, uv.x);
    
    float t = mod(TIME * speed, 8.0) * 0.78539816;
    t += phase * 6.2831853 * 0.25;
    
    float vortex = a * vortexArms + log(r + 0.05) * swirlTwist - t * 3.0;
    float plasma = sin(vortex) * cos(r * 8.0 - t * 2.0);
    plasma += sin(uv.x * 6.0 + sin(t)) * cos(uv.y * 6.0 + cos(t)) * 0.5;
    
    float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * audioBass * 0.5;
    plasma += beat * sin(r * 20.0 - t * 8.0);
    
    vec3 col = 0.5 + 0.5 * cos(6.2831853 * (plasma * colorSpread * 0.25 + hueShift + vec3(0.0, 0.33, 0.67)));
    col *= smoothstep(0.02, 0.25, r);
    col = pow(col, vec3(1.3)) * glowIntensity * 1.4;
    
    gl_FragColor = vec4(col, 1.0);
}
