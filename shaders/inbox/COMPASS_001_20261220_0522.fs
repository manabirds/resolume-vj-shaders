/*{
  "ISFVSN": "2.0",
  "VSN": "1.0",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Celestial astrolabe compass with tilted orbital rings on pitch-black background",
  "INPUTS": [
    {
      "NAME": "uSpeed",
      "TYPE": "float",
      "DEFAULT": 0.4,
      "MIN": 0.0,
      "MAX": 2.5
    },
    {
      "NAME": "uScale",
      "TYPE": "float",
      "DEFAULT": 1.0,
      "MIN": 0.5,
      "MAX": 2.0
    },
    {
      "NAME": "uTicks",
      "TYPE": "float",
      "DEFAULT": 72.0,
      "MIN": 24.0,
      "MAX": 144.0
    },
    {
      "NAME": "uTilt",
      "TYPE": "float",
      "DEFAULT": 0.45,
      "MIN": 0.0,
      "MAX": 1.0
    },
    {
      "NAME": "uAudioMid",
      "TYPE": "float",
      "DEFAULT": 0.0,
      "MIN": 0.0,
      "MAX": 1.0
    },
    {
      "NAME": "uAlphaMode",
      "TYPE": "bool",
      "DEFAULT": true
    },
    {
      "NAME": "primaryColor",
      "TYPE": "color",
      "DEFAULT": [1.0, 0.8, 0.2, 1.0]
    }
  ]
}*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    uv *= uScale;
    
    float t = mod(TIME * uSpeed, 8.0) * 0.78539816;
    vec2 tCircle = vec2(cos(t), sin(t));
    
    float r = length(uv);
    float a = atan(uv.y, uv.x);
    
    // Concentric Rings & Ticks
    float ring1 = abs(r - 0.4);
    float ring2 = abs(r - 0.6);
    float ring3 = abs(r - 0.8);
    
    float ticks = abs(fract(a * uTicks / 6.2831853 + 0.5) - 0.5);
    float tickMask = step(0.35, ticks) * step(0.7, r) * step(r, 0.82);
    
    // Elliptical Orbital Rings (4 constant loops)
    float orbitAcc = 0.0;
    for(int i = 1; i <= 4; i++) {
        float fi = float(i);
        float rotAngle = t * (fi * 0.5 - 1.0);
        mat2 rot = mat2(cos(rotAngle), -sin(rotAngle), sin(rotAngle), cos(rotAngle));
        vec2 uvRot = rot * uv;
        uvRot.y /= (uTilt + fi * 0.1);
        float dist = abs(length(uvRot) - (0.3 + fi * 0.1));
        orbitAcc += smoothstep(0.012, 0.0, dist);
    }
    
    float coreRing = smoothstep(0.008, 0.0, min(ring1, min(ring2, ring3))) + tickMask;
    float audioMod = pow(clamp(uAudioMid + audioMed, 0.0, 1.0), 2.5);
    
    float luma = coreRing + orbitAcc * 0.8;
    luma *= (1.0 + audioMod * 2.5);
    luma = smoothstep(0.02, 0.08, luma);
    
    vec3 col = primaryColor.rgb * luma * 1.5;
    col += vec3(0.0, 0.8, 1.0) * coreRing * 0.5;
    
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0) : 1.0;
    
    gl_FragColor = vec4(col, alpha);
}
