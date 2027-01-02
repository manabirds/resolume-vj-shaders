/*{
  "ISFVSN": "2.0",
  "TYPE": "FF_SOURCE",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Towering symmetric neon portal arches and thick sweeping volumetric laser fans roar forward from a monumental black mainstage void, igniting crisp glowing ribbon trails built for peak festival impact.",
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
      "DEFAULT": 2.0,
      "MIN": 0.5,
      "MAX": 5.0
    },
    {
      "NAME": "uGlow",
      "TYPE": "float",
      "DEFAULT": 1.2,
      "MIN": 0.0,
      "MAX": 2.0
    },
    {
      "NAME": "uLaserDensity",
      "TYPE": "float",
      "DEFAULT": 8.0,
      "MIN": 2.0,
      "MAX": 16.0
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
  float t = mod(TIME * uSpeed, 8.0) / 8.0 * 6.2831853;
  
  vec3 col = vec3(0.0);
  
  // Perspective arches
  float r = abs(uv.x) * uScale;
  float arch = abs(r - (0.8 + 0.2 * sin(uv.y * 3.0 + t)));
  float archLine = smoothstep(0.08, 0.0, arch);
  
  // Laser fans
  float theta = atan(uv.y, uv.x);
  float laser = pow(0.5 + 0.5 * cos(theta * uLaserDensity + t * 2.0), 4.0);
  
  col += vec3(1.0, 0.1, 0.5) * archLine * uGlow;
  col += vec3(0.0, 0.8, 1.0) * laser * (1.0 - abs(uv.x)) * 0.8;
  
  float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
  float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
  
  gl_FragColor = vec4(col, alpha);
}
