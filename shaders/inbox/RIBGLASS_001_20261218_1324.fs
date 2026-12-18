/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Fluted Ribbed Glass Iridescent Refraction",
  "TYPE": "FF_SOURCE",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 4.0 },
    { "NAME": "uRibs", "TYPE": "float", "DEFAULT": 24.0, "MIN": 4.0, "MAX": 64.0 },
    { "NAME": "uRefraction", "TYPE": "float", "DEFAULT": 0.18, "MIN": 0.0, "MAX": 0.5 },
    { "NAME": "uIridescence", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.2, "MAX": 3.0 },
    { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float tau = 6.2831853;
  float t = mod(TIME * uSpeed, 8.0) / 8.0 * tau;
  
  // Cylindrical lens rib normal
  float ribU = fract(uv.x * uRibs) - 0.5;
  float lensN = sqrt(max(0.25 - ribU * ribU, 0.0)) * sign(ribU);
  
  vec2 refrUV = uv + vec2(lensN * uRefraction, 0.0);
  refrUV.y += sin(refrUV.x * 4.0 + t) * 0.2;
  
  float pattern = sin(refrUV.x * 6.0 + t) * cos(refrUV.y * 6.0 - t);
  vec3 col = 0.5 + 0.5 * cos(tau * (uIridescence * pattern + vec3(0.0, 0.33, 0.67)));
  
  // Highlight sheen on ribs
  float sheen = pow(max(0.0, 1.0 - abs(ribU * 2.0)), 8.0);
  col += sheen * 0.4 * (1.0 + pow(clamp(uAudioMid + audioMed, 0.0, 1.0), 2.0));
  
  gl_FragColor = vec4(col, 1.0);
}
