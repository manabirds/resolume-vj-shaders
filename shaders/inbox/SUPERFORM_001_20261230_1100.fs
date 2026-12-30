/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] A luminous Gielis superformula sigil smoothly refolds its razor-crisp concentric contour shells between five-lobed blossoms, razor-tipped stars, and rounded shields across pure pitch blackness.",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.4, "MAX": 2.5 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 2.5 },
    { "NAME": "uLobes", "TYPE": "float", "DEFAULT": 6.0, "MIN": 3.0, "MAX": 12.0 },
    { "NAME": "uMorph", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uLayers", "TYPE": "float", "DEFAULT": 8.0, "MIN": 3.0, "MAX": 16.0 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }

// Gielis Superformula evaluation
float gielisR(float theta, float m, float n1, float n2, float n3) {
  float t = m * theta / 4.0;
  float c = cos(t);
  float s = sin(t);
  float t1 = pow(abs(c), n2);
  float t2 = pow(abs(s), n3);
  return pow(t1 + t2, -1.0 / n1);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  uv /= max(uScale, 0.1);
  
  float kick = shapeAudio(uAudioLow);
  float tLoop = mod(TIME * uSpeed, 8.0) * (6.2831853 / 8.0);
  
  // Subtle slow rotational hover
  float spin = sin(tLoop) * 0.15;
  mat2 rot = mat2(cos(spin), -sin(spin), sin(spin), cos(spin));
  vec2 p = rot * uv;
  
  float r = length(p);
  float theta = atan(p.y, p.x);
  
  // Morphing parameters over loop cycle
  float morphParam = uMorph + sin(tLoop) * 0.25 + kick * 0.2;
  float n1 = mix(1.2, 0.4, morphParam);
  float n2 = mix(1.0, 3.5, morphParam);
  float n3 = mix(1.0, 3.5, morphParam);
  
  float shapeRad = gielisR(theta, uLobes, n1, n2, n3);
  float normDist = r / max(shapeRad, 0.001);
  
  // Concentric contour iso-lines
  float shellCoord = normDist * uLayers - tLoop * 0.4;
  float shellFrac = fract(shellCoord);
  float fw = max(fwidth(shellCoord), 0.001);
  float shellLine = smoothstep(0.08 + fw, 0.08 - fw, abs(shellFrac - 0.5));
  float shellGlow = exp(-abs(shellFrac - 0.5) * 16.0);
  
  // Perimeter bound
  float boundCut = smoothstep(1.3, 0.8, normDist);
  
  // Cosine palette gradient: Cyan to Royal Violet with hot white nodes
  vec3 cCyan = vec3(0.0, 0.85, 1.0);
  vec3 cViolet = vec3(0.65, 0.1, 0.95);
  vec3 cWhite = vec3(1.0, 1.0, 1.0);
  
  vec3 col = mix(cCyan, cViolet, sin(normDist * 4.0 + tLoop) * 0.5 + 0.5);
  col = col * (shellLine * 1.5 + shellGlow * 0.8) * boundCut * uGlow;
  col += shellLine * cWhite * boundCut * 0.6;
  
  // Black floor cut & Alpha output
  float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
  col *= smoothstep(0.02, 0.08, luma);
  
  float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, alpha);
}
