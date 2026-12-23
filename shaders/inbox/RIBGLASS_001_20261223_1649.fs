/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer4 / Main Visual Loop] Fluted Ribbed Glass Refraction Flow",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 4.0 },
    { "NAME": "uRibs", "TYPE": "float", "DEFAULT": 24.0, "MIN": 4.0, "MAX": 64.0 },
    { "NAME": "uRefraction", "TYPE": "float", "DEFAULT": 0.18, "MIN": 0.0, "MAX": 0.5 },
    { "NAME": "uIridescence", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.2, "MAX": 3.0 },
    { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }

vec3 cosinePal(float t) {
  return vec3(0.5) + vec3(0.5) * cos(6.28318 * (vec3(1.0) * t + vec3(0.0, 0.33, 0.67)));
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float tLoop = mod(TIME * uSpeed, 8.0) * (6.2831853 / 8.0);
  float midAudio = shapeAudio(uAudioMid);
  
  // Cylindrical fluted rib lens simulation
  float ribCoord = fract(uv.x * uRibs) - 0.5;
  float ribNormalX = ribCoord * 2.0;
  float ribZ = sqrt(max(1.0 - ribNormalX * ribNormalX, 0.01));
  
  // Refraction displacement with chromatic offset
  vec2 refrUV = uv + vec2(ribNormalX * uRefraction, 0.0);
  
  float fluidP = sin(refrUV.y * 3.5 + tLoop) + cos(refrUV.x * 2.5 - tLoop * 1.5) + midAudio * 0.6;
  float fluidP2 = sin(refrUV.x * 4.0 + refrUV.y * 2.0 + tLoop * 2.0);
  
  float tVal = (fluidP + fluidP2 * 0.5) * uIridescence;
  vec3 col = vec3(0.0);
  col.r = cosinePal(tVal + 0.04 * ribNormalX).r;
  col.g = cosinePal(tVal).g;
  col.b = cosinePal(tVal - 0.04 * ribNormalX).b;
  
  // Specular rib highlight
  float spec = pow(max(ribZ, 0.0), 16.0) * 0.45;
  col += vec3(spec);
  
  col = col / (col + vec3(1.0));
  gl_FragColor = vec4(col, 1.0);
}
