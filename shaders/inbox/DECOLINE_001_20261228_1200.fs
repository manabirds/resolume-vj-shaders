/*{
  "ISFVSN": "2.0",
  "TYPE": "FF_SOURCE",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Sleek golden art deco architectural steps frame a pitch-black center stage designed for high-contrast logo clarity.",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "uCenterGap", "TYPE": "float", "DEFAULT": 0.4, "MIN": 0.35, "MAX": 0.7 },
    { "NAME": "uStepCount", "TYPE": "float", "DEFAULT": 6.0, "MIN": 2.0, "MAX": 12.0 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float r = length(uv);
    float ax = abs(uv.x);
    float t = mod(TIME * uSpeed, 8.0) / 8.0 * 6.2831853;
    
    float audioMod = pow(clamp(audioBass + uAudioLow, 0.0, 1.0), 2.5);
    
    float arch = 0.0;
    for(float i = 0.0; i < 12.0; i++) {
        if(i >= uStepCount) break;
        float border = 0.4 + i * 0.05;
        arch += smoothstep(0.01, 0.0, abs(ax - border)) * step(uv.y, 0.3 + i * 0.02);
    }
    
    vec3 col = vec3(0.9, 0.8, 0.5) * arch * (1.0 + audioMod * 2.0);
    col *= uGlow;
    
    float safe = smoothstep(uCenterGap - 0.05, uCenterGap + 0.02, r);
    col *= safe;
    
    float lum = dot(col, vec3(0.2126, 0.7152, 0.0722));
    float alpha = clamp(lum * 1.5, 0.0, 1.0);
    
    gl_FragColor = vec4(col, alpha);
}
