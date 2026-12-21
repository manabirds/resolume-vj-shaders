/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Anti-Aliased LED Dot-Matrix Wave Amplitude Field",
  "TYPE": "generator",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 4.0 },
    { "NAME": "uGridScale", "TYPE": "float", "DEFAULT": 36.0, "MIN": 16.0, "MAX": 72.0 },
    { "NAME": "uWaveFreq", "TYPE": "float", "DEFAULT": 2.5, "MIN": 0.8, "MAX": 6.0 },
    { "NAME": "uDotContrast", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.4, "MAX": 2.5 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/
#define TWO_PI 6.28318530718

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float loopT = mod(TIME * uSpeed, 8.0) / 8.0 * TWO_PI;
    float bassBoost = pow(clamp(uAudioLow, 0.0, 1.0), 2.5) + audioBass * 0.5;

    vec2 gridUV = uv * uGridScale;
    vec2 cellId = floor(gridUV) / uGridScale;
    vec2 cellFract = fract(gridUV) - 0.5;

    // Interference wave field sampled at cell center
    float d1 = length(cellId - vec2(0.25 * cos(loopT), 0.25 * sin(loopT)));
    float d2 = length(cellId + vec2(0.25 * sin(loopT), 0.25 * cos(loopT)));
    float wave1 = sin(d1 * uWaveFreq * 12.0 - loopT * 2.0);
    float wave2 = cos(d2 * uWaveFreq * 10.0 + loopT * 1.5);
    float amp = clamp((wave1 + wave2) * 0.25 + 0.5, 0.0, 1.0);
    amp = pow(amp, uDotContrast) * (1.0 + bassBoost * 1.2);

    float maxRadius = 0.44;
    float radius = clamp(amp * maxRadius, 0.04, maxRadius);
    float dDot = length(cellFract);
    float dotCircle = smoothstep(radius, radius - 0.06, dDot);

    vec3 cCool = mix(vec3(0.0, 0.6, 1.0), vec3(0.2, 0.9, 0.8), amp);
    vec3 cHot = vec3(1.0, 0.2, 0.7);
    vec3 col = mix(cCool, cHot, clamp((amp - 0.7) * 3.0, 0.0, 1.0));
    col += vec3(1.0) * smoothstep(0.9, 1.1, amp) * 0.8;
    col *= dotCircle * smoothstep(0.95, 0.35, length(uv));

    col = col / (col + vec3(1.0));
    float luma = dot(col, vec3(0.299, 0.587, 0.114));
    col *= smoothstep(0.02, 0.08, luma);
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
