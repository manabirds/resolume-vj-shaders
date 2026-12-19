/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "High-Contrast Laser Moire Interference Overlay",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 4.0 },
    { "NAME": "uDensity", "TYPE": "float", "DEFAULT": 28.0, "MIN": 5.0, "MAX": 80.0 },
    { "NAME": "uOffset", "TYPE": "float", "DEFAULT": 0.35, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uSharpness", "TYPE": "float", "DEFAULT": 12.0, "MIN": 2.0, "MAX": 30.0 },
    { "NAME": "uAudioFFT", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
mat2 rot(float a) { return mat2(cos(a), -sin(a), sin(a), cos(a)); }

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) * 0.78539816;
    float fft = pow(clamp(uAudioFFT, 0.0, 1.0), 2.5);

    vec2 p1 = uv - vec2(cos(t) * uOffset, sin(t) * uOffset * 0.5);
    vec2 p2 = rot(t * 0.5) * (uv + vec2(sin(t * 0.8) * 0.2, 0.0));

    float wave1 = sin(length(p1) * (uDensity + fft * 15.0) - t * 4.0);
    float wave2 = sin(p2.x * uDensity + cos(p2.y * 5.0 + t));

    float pattern = wave1 * wave2;
    float laser = exp(-abs(pattern) * (uSharpness + fft * 10.0));
    
    vec3 laserCol = mix(vec3(0.0, 1.0, 0.7), vec3(0.9, 0.0, 1.0), sin(pattern * 3.0 + hueShift * 6.28318) * 0.5 + 0.5);
    vec3 col = laserCol * laser * 1.5;
    
    float luma = max(col.r, max(col.g, col.b));
    col *= smoothstep(0.04, 0.12, luma);
    float alpha = uAlphaMode ? clamp(luma * 1.3, 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
