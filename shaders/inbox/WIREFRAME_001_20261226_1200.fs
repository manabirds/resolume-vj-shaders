/*{
  "ISFVSN": "2.0",
  "TYPE": "SOURCE",
  "DESCRIPTION": "A retro-futuristic perspective wireframe landscape races toward a glowing horizon line, casting bright bloom effects across an otherwise pitch-black night sky.",
  "INPUTS": [
    {
      "NAME": "uSpeed",
      "TYPE": "float",
      "DEFAULT": 1.2,
      "MIN": 0.0,
      "MAX": 5.0
    },
    {
      "NAME": "uGridDensity",
      "TYPE": "float",
      "DEFAULT": 1.0,
      "MIN": 0.4,
      "MAX": 3.0
    },
    {
      "NAME": "uMountainHeight",
      "TYPE": "float",
      "DEFAULT": 0.6,
      "MIN": 0.0,
      "MAX": 1.5
    },
    {
      "NAME": "uHorizonGlow",
      "TYPE": "float",
      "DEFAULT": 1.0,
      "MIN": 0.2,
      "MAX": 2.5
    },
    {
      "NAME": "uAudioLow",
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
void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  vec3 col = vec3(0.0);
  float horizonY = -0.15;
  
  if (uv.y < horizonY) {
    float invY = 1.0 / max(horizonY - uv.y, 0.001);
    float loopProgress = mod(TIME * uSpeed * 0.5, 8.0) / 8.0;
    float t = loopProgress * 6.2831853;
    float pz = invY + t;
    float px = uv.x * invY;
    
    float mtn = uMountainHeight * (sin(px * 3.0 + t) * 0.5 + 0.5) * exp(-abs(px) * 0.5);
    float gridDist = abs(fract(pz * uGridDensity * 2.0) - 0.5) / fwidth(pz * uGridDensity * 2.0);
    float lineDist = abs(fract(px * uGridDensity * 4.0) - 0.5) / fwidth(px * uGridDensity * 4.0);
    
    float line = min(gridDist, lineDist);
    float lineMask = 1.0 - clamp(line * 0.5, 0.0, 1.0);
    
    float audioBoost = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
    vec3 terrainCol = mix(vec3(0.0, 0.8, 1.0), vec3(0.9, 0.3, 1.0), sin(px + pz) * 0.5 + 0.5);
    col = terrainCol * lineMask * (invY * 0.15) * (1.0 + audioBoost * 2.0);
  } else {
    float glow = uHorizonGlow / max(abs(uv.y - horizonY) + 0.05, 0.001);
    col += vec3(0.0, 0.5, 1.0) * glow * 0.08;
  }
  
  col = (1.0 - exp(-col * 1.3));
  float lum = dot(col, vec3(0.2126, 0.7152, 0.0722));
  float alpha = 1.0;
  if (uAlphaMode) {
    col *= smoothstep(0.02, 0.08, lum);
    alpha = clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0);
  }
  gl_FragColor = vec4(col, alpha);
}
