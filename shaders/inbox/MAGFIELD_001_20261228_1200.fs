/*{
  "ISFVSN": "2.0",
  "TYPE": "FF_SOURCE",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Luminous cyan magnetic flux arcs sweep continuously between twin focal poles against a pure absolute black void.",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "uPoleDist", "TYPE": "float", "DEFAULT": 0.4, "MIN": 0.1, "MAX": 0.8 },
    { "NAME": "uFieldDensity", "TYPE": "float", "DEFAULT": 10.0, "MIN": 4.0, "MAX": 20.0 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) / 8.0 * 6.2831853;
    
    vec2 p1 = vec2(-uPoleDist, 0.0);
    vec2 p2 = vec2(uPoleDist, 0.0);
    
    float d1 = length(uv - p1);
    float d2 = length(uv - p2);
    float field = log(d1 / d2 + 1e-5);
    
    float flux = abs(sin(field * uFieldDensity - t * 2.0));
    flux = smoothstep(0.1, 0.0, flux);
    
    float audioMod = pow(clamp(audioBass + uAudioLow, 0.0, 1.0), 2.5);
    
    vec3 col = vec3(0.1, 0.8, 1.0) * flux * (1.0 + audioMod * 2.0) * uGlow;
    
    float lum = dot(col, vec3(0.2126, 0.7152, 0.0722));
    float alpha = clamp(lum * 1.5, 0.0, 1.0);
    
    gl_FragColor = vec4(col, alpha);
}
