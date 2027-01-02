/*{ "ISFVSN": "2.0", "TYPE": "FF_SOURCE", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Stark razor-sharp stripes bend dramatically around breathing spherical lens inversions suspended over pure black, generating hypnotic kinetic depth as alternating bands glide smoothly across every curved dome.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 2.0 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.1, "MAX": 2.0 }, { "NAME": "uBulge", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 1.5 }, { "NAME": "uArcFreq", "TYPE": "float", "DEFAULT": 15.0, "MIN": 5.0, "MAX": 30.0 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    uv /= max(uScale, 0.01);
    float r = length(uv);
    float t = mod(TIME * uSpeed, 8.0) * 0.78539816;
    float audioMod = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
    
    float bulgeFactor = 1.0 + uBulge * exp(-r * 3.0) * (1.0 + audioMod * 0.5);
    vec2 warpedUV = uv * bulgeFactor;
    
    float pattern = sin(length(warpedUV) * uArcFreq - t * 3.0 + atan(warpedUV.y, warpedUV.x) * 3.0);
    float line = smoothstep(0.4, 0.5, abs(pattern)) * uGlow;
    
    vec3 col = mix(vec3(0.0, 0.8, 1.0), vec3(1.0, 1.0, 1.0), line);
    col = col / (1.0 + col);
    
    float lum = max(col.r, max(col.g, col.b));
    float alpha = uAlphaMode ? clamp(lum, 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col * line, alpha);
}
