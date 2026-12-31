/*{ "ISFVSN": "2.0", "TYPE": "FF_SOURCE", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Razor-sharp concentric circular rings slice across a tilted rotating parallel laser grating over vast pitch-black emptiness, locking into shifting high-contrast optical beat lobes that slide and invert as differential phase slip opens dramatic moire moats.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 4.0 }, { "NAME": "uDensity", "TYPE": "float", "DEFAULT": 28.0, "MIN": 5.0, "MAX": 80.0 }, { "NAME": "uOffset", "TYPE": "float", "DEFAULT": 0.35, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uSharpness", "TYPE": "float", "DEFAULT": 12.0, "MIN": 2.0, "MAX": 30.0 }, { "NAME": "uAudioFFT", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float lp = mod(TIME * uSpeed, 8.0) / 8.0;
    float t = lp * 6.2831853;
    float fft = shapeAudio(audioFFT);
    
    float r = length(uv);
    float ring = sin((r - t * 0.2) * uDensity);
    
    float ang = atan(uv.y, uv.x) + t * 0.1;
    float grating = sin(uv.x * uDensity * cos(ang) - uv.y * uDensity * sin(ang) + uOffset);
    
    float moire = abs(ring * grating);
    float line = pow(clamp(1.0 - moire, 0.0, 1.0), uSharpness);
    line += fft * 0.5;
    
    vec3 col = vec3(0.1, 0.9, 1.0) * line;
    col = col / (1.0 + col);
    
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    float alpha = uAlphaMode ? smoothstep(0.02, 0.08, luma) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
