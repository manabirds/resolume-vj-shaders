/*{
  "ISFVSN": "2.0",
  "TYPE": "SOURCE",
  "DESCRIPTION": "A supermassive black hole event horizon bends light into a glowing relativistic accretion disk and fiery corona.",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 4.0 },
    { "NAME": "uRadius", "TYPE": "float", "DEFAULT": 0.28, "MIN": 0.1, "MAX": 0.5 },
    { "NAME": "uSwirl", "TYPE": "float", "DEFAULT": 1.8, "MIN": 0.0, "MAX": 5.0 },
    { "NAME": "uCorona", "TYPE": "float", "DEFAULT": 7.5, "MIN": 2.0, "MAX": 20.0 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float r = length(uv);
    float theta = atan(uv.y, uv.x);
    
    float t = mod(TIME * uSpeed * 0.4, 8.0) * 0.78539816;
    vec2 tCircle = vec2(cos(t), sin(t));
    
    // Gravitational lensing swirl
    float lensedTheta = theta + uSwirl / max(r, 0.05) - tCircle.x * 1.5;
    
    // Event horizon mask
    float horizon = smoothstep(uRadius, uRadius + 0.02, r);
    
    // Accretion disk filaments using polar noise approximation
    float diskNoise = sin(lensedTheta * 6.0 + tCircle.y * 3.0) * cos(r * 20.0 - t * 2.0);
    diskNoise += 0.5 * sin(lensedTheta * 12.0 - t * 4.0);
    
    float bass = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
    float coronaFalloff = exp(-abs(r - uRadius) * uCorona) * (1.0 + bass * 1.5);
    
    vec3 cyanColor = vec3(0.05, 0.5, 0.9);
    vec3 goldColor = vec3(1.0, 0.6, 0.1);
    vec3 whiteColor = vec3(0.9, 0.95, 1.0);
    
    vec3 col = mix(cyanColor, goldColor, clamp(diskNoise * 0.5 + 0.5, 0.0, 1.0));
    col += whiteColor * max(diskNoise, 0.0) * 0.8;
    col *= coronaFalloff;
    
    // Absolute black center
    col *= horizon;
    
    // Black floor clipping
    float lum = dot(col, vec3(0.2126, 0.7152, 0.0722));
    col *= smoothstep(0.02, 0.08, lum);
    
    float alpha = 1.0;
    if (uAlphaMode) {
        alpha = clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0);
    }
    
    gl_FragColor = vec4(col, alpha);
}
