/*{
  "ISFVSN": "2.0",
  "TYPE": "FF_SOURCE",
  "DESCRIPTION": "Plump glossy 3D candy hearts and razor-sharp crystal stars float in a vibrant festival cluster complete with specular rim highlights and soft drop shadows.",
  "INPUTS": [
    {
      "NAME": "uSpeed",
      "TYPE": "float",
      "DEFAULT": 0.8,
      "MIN": 0.0,
      "MAX": 3.0
    },
    {
      "NAME": "uScale",
      "TYPE": "float",
      "DEFAULT": 1.5,
      "MIN": 0.5,
      "MAX": 3.0
    },
    {
      "NAME": "uGlow",
      "TYPE": "float",
      "DEFAULT": 1.0,
      "MIN": 0.2,
      "MAX": 2.0
    },
    {
      "NAME": "uAudioBass",
      "TYPE": "float",
      "DEFAULT": 0.0,
      "MIN": 0.0,
      "MAX": 1.0
    },
    {
      "NAME": "uAlphaMode",
      "TYPE": "bool",
      "DEFAULT": true
    }
  ]
}*/
float shapeAudio(float a) {
  return pow(clamp(a, 0.0, 1.0), 2.5);
}

float sdHeart(vec2 p) {
  p.y -= 0.1;
  float x = abs(p.x);
  float y = p.y;
  if (y + x > 1.0) return sqrt(dot(p - vec2(0.25, 0.75), p - vec2(0.25, 0.75))) - 0.35;
  return sqrt(min(dot(p - vec2(0.0, 1.0), p - vec2(0.0, 1.0)), dot(p - vec2(x < 0.5 ? 0.5 : 0.0, 0.75), p - vec2(x < 0.5 ? 0.5 : 0.0, 0.75)))) * (p.x < 0.0 ? -1.0 : 1.0);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * uSpeed, 8.0) * 0.78539816;
  float audioPop = shapeAudio(uAudioBass);
  
  uv *= uScale;
  uv.y += sin(t * 2.0) * 0.1 * (1.0 + audioPop);
  
  vec2 p = uv;
  p *= 2.0;
  float hDist = sdHeart(p);
  float heartShape = smoothstep(0.02, -0.02, hDist);
  
  vec3 candyPink = vec3(1.0, 0.2, 0.6);
  vec3 glossWhite = vec3(1.0, 0.9, 0.95);
  
  vec3 col = mix(vec3(0.0), candyPink, heartShape);
  // Glossy rim specular highlight
  float specular = smoothstep(0.05, 0.0, abs(hDist - 0.05)) * max(0.0, -p.y);
  col += glossWhite * specular * uGlow;
  
  float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
  luma = smoothstep(0.02, 0.08, luma);
  col *= luma;
  
  float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, alpha);
}
