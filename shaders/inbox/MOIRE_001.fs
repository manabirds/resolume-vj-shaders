/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Ultra-sharp Concentric x Grid Laser Moire",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 4.0 },
    { "NAME": "uDensity", "TYPE": "float", "DEFAULT": 28.0, "MIN": 5.0, "MAX": 80.0 },
    { "NAME": "uOffset", "TYPE": "float", "DEFAULT": 0.35, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uSharpness", "TYPE": "float", "DEFAULT": 12.0, "MIN": 2.0, "MAX": 30.0 },
    { "NAME": "uAudioFFT", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float loopT = mod(TIME * uSpeed, 8.0) / 8.0 * 6.2831853;
    float fft = shapeAudio(uAudioFFT);
    
    float rot = loopT * 0.25;
    mat2 mRot = mat2(cos(rot), -sin(rot), sin(rot), cos(rot));
    vec2 rUV = mRot * uv;
    
    vec2 cPos1 = vec2(sin(loopT * 0.5) * uOffset * 0.5, 0.0);
    vec2 cPos2 = -cPos1;
    
    float d1 = length(uv - cPos1);
    float d2 = length(uv - cPos2);
    
    float wave1 = sin(d1 * uDensity - loopT);
    float wave2 = sin(d2 * uDensity + loopT);
    float grid = sin(rUV.x * uDensity * 0.75 + rUV.y * uDensity * 0.75);
    
    float pattern = (wave1 + wave2 + grid) * 0.3333;
    float sharp = exp(-abs(pattern) * (uSharpness + fft * 8.0));
    
    vec3 cCyan = vec3(0.0, 0.85, 1.0);
    vec3 cPink = vec3(1.0, 0.15, 0.75);
    vec3 cWhite = vec3(1.0, 1.0, 1.0);
    
    vec3 col = mix(cCyan, cPink, sin(d1 * 10.0 + loopT) * 0.5 + 0.5) * sharp;
    col += cWhite * pow(sharp, 3.0) * (0.8 + fft);
    
    float vignette = 1.0 - smoothstep(0.65, 0.95, length(uv));
    col *= vignette;
    
    float luma = dot(col, vec3(0.299, 0.587, 0.114));
    col *= smoothstep(0.02, 0.08, luma);
    
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
