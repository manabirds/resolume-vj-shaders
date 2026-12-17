/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "warpStrength", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.2, "MAX": 2.5 },
    { "NAME": "turbulence", "TYPE": "float", "DEFAULT": 2.2, "MIN": 0.5, "MAX": 5.0 },
    { "NAME": "colorFlow", "TYPE": "float", "DEFAULT": 1.1, "MIN": 0.1, "MAX": 2.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "tint", "TYPE": "color", "DEFAULT": [0.8, 0.2, 1.0, 1.0] }
  ]
}*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * speed, 8.0) * (6.2831853 / 8.0);
    vec2 circT = vec2(cos(t), sin(t));
    
    float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * audioMed * 0.25;
    
    // Domain warping layers for neon plasma ribbons
    vec2 q = uv * turbulence;
    vec2 w1 = vec2(
        sin(q.x + circT.x + q.y * 1.4),
        cos(q.y + circT.y - q.x * 1.2)
    );
    
    vec2 w2 = vec2(
        sin(q.y + w1.x * warpStrength + circT.y * 1.2),
        cos(q.x + w1.y * warpStrength + circT.x * 1.2)
    );
    
    vec2 finalP = q + w2 * warpStrength;
    float v = sin(finalP.x * 1.8 + t) * cos(finalP.y * 1.8 - t);
    v += sin(length(finalP - circT * 0.5) * 2.5 - t * 1.5);
    
    // Iridescent Aurora Color mapping
    float colorVal = v * 0.35 + t * 0.15 * colorFlow;
    vec3 c1 = vec3(0.5, 0.5, 0.5);
    vec3 c2 = vec3(0.5, 0.5, 0.5);
    vec3 c3 = vec3(1.0, 1.0, 1.0);
    vec3 c4 = vec3(0.15, 0.45, 0.75) + hueShift;
    
    vec3 plasma = c1 + c2 * cos(6.2831853 * (c3 * colorVal + c4));
    plasma = mix(plasma, tint.rgb, 0.35) * (0.8 + 0.4 * v + beat);
    
    // Atmospheric soft vignetting without crushing center
    float vig = 1.0 - dot(uv * 0.6, uv * 0.6);
    plasma *= clamp(vig, 0.3, 1.0);
    
    gl_FragColor = vec4(clamp(plasma, 0.0, 1.0), 1.0);
}
