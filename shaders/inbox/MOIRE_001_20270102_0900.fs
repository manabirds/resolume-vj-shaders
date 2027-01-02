/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] High-contrast concentric circular wave rings collide with a slowly rotating parallel line grating to conjure hypnotic kinetic moire beats across pure black.",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 4.0 },
    { "NAME": "uDensity", "TYPE": "float", "DEFAULT": 28.0, "MIN": 5.0, "MAX": 80.0 },
    { "NAME": "uOffset", "TYPE": "float", "DEFAULT": 0.35, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uSharpness", "TYPE": "float", "DEFAULT": 12.0, "MIN": 2.0, "MAX": 30.0 },
    { "NAME": "uAudioFFT", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/
void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * uSpeed, 8.0) * 0.785398;
  float fft = pow(clamp(uAudioFFT, 0.0, 1.0), 2.5);

  // Polar concentric circular waves from off-axis center
  vec2 pole = vec2(sin(t) * uOffset, cos(t) * (uOffset * 0.5));
  float r = length(uv - pole);
  float wave = sin(r * uDensity - t * 3.14159265);

  // Rotating linear grating
  float rotAng = t * 0.5;
  mat2 rot = mat2(cos(rotAng), -sin(rotAng), sin(rotAng), cos(rotAng));
  vec2 rotUV = rot * uv;
  float grating = sin(rotUV.x * uDensity + t * 1.57);

  // Multiplicative interference
  float moire = wave * grating;
  float beam = exp(-abs(1.0 - moire) * uSharpness);
  beam += exp(-abs(wave) * (uSharpness * 0.75)) * 0.35;

  vec3 cyan = vec3(0.05, 0.85, 1.0);
  vec3 magenta = vec3(1.0, 0.1, 0.65);
  vec3 col = mix(cyan, magenta, 0.5 + 0.5 * sin(r * 5.0 + t)) * beam * (1.0 + fft * 1.5);

  col = col / (1.0 + col);
  float luma = max(col.r, max(col.g, col.b));
  col *= smoothstep(0.02, 0.08, luma);
  float alpha = uAlphaMode ? clamp(luma * 1.3, 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, alpha);
}
