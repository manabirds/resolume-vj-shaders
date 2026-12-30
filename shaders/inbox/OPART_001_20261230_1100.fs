/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] A levitating glass-free spherical lens illusion bends razor-sharp parallel crescent arcs into a bulging optical globe that twists oppositely inside and outside its equator.",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.4, "MAX": 2.5 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 2.0 },
    { "NAME": "uBulge", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uArcFreq", "TYPE": "float", "DEFAULT": 24.0, "MIN": 8.0, "MAX": 60.0 },
    { "NAME": "uCenterDim", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  uv /= max(uScale, 0.1);
  
  float t = mod(TIME * uSpeed, 8.0) * (6.2831853 / 8.0);
  float kick = shapeAudio(uAudioLow);
  float r = length(uv);
  
  // Stereographic / spherical dome refraction
  float lensR = 0.45 + kick * 0.05;
  vec2 p = uv;
  if (r < lensR) {
    float z = sqrt(max(lensR * lensR - r * r, 0.0));
    float bulgeFactor = (1.0 + (uBulge + kick * 0.8) * (z / lensR));
    p *= bulgeFactor;
    // Counter-shearing torsional phase slippage inside dome
    float ang = sin(t) * 0.6 * (1.0 - r / lensR);
    mat2 rot = mat2(cos(ang), -sin(ang), sin(ang), cos(ang));
    p = rot * p;
  } else {
    // Outside equator subtle counter rotation
    float angOutside = -sin(t * 0.5) * 0.25 * (lensR / max(r, 0.001));
    mat2 rotOut = mat2(cos(angOutside), -sin(angOutside), sin(angOutside), cos(angOutside));
    p = rotOut * p;
  }
  
  // Periodic arcs with antialiasing
  float arcWave = sin(p.y * uArcFreq + sin(p.x * 6.0 + t) * 1.5 + t * 2.0);
  float fw = max(fwidth(arcWave), 0.001);
  float arcLine = smoothstep(0.7 - fw, 0.7 + fw, arcWave);
  float borderRing = smoothstep(0.015, 0.0, abs(r - lensR));
  
  // Color layering: Ice-white & Electric Cyan with UV fringe
  vec3 colCyan = vec3(0.0, 0.85, 1.0);
  vec3 colWhite = vec3(1.0, 1.0, 1.0);
  vec3 colUV = vec3(0.65, 0.1, 1.0);
  
  vec3 col = mix(colUV * 0.4, colCyan, arcLine);
  col = mix(col, colWhite, pow(max(arcWave, 0.0), 4.0));
  col += borderRing * colCyan * 1.5 * uGlow;
  
  // Spherical shading rim
  if (r < lensR) {
    col += vec3(0.2, 0.8, 1.0) * pow(r / lensR, 3.0) * 0.7;
  }
  
  // Center dim safe mask
  if (uCenterDim > 0.001) {
    col *= smoothstep(0.15 * uCenterDim, 0.35 * uCenterDim, r);
  }
  
  // Tonemap & Black floor cut
  col *= uGlow;
  col = col / (1.0 + col);
  float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
  col *= smoothstep(0.02, 0.08, luma);
  
  float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, alpha);
}
