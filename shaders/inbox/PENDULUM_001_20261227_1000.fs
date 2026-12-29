/*{
  "ISFVSN": "2.0",
  "TYPE": "SOURCE",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Luminous orbs swing smoothly from an arched bank of ceiling pivot pins, leaving crisp fading velocity arcs as polyrhythmic ratios weave alternating aligned waves and braided cascades.",
  "INPUTS": [
    {
      "NAME": "uSpeed",
      "TYPE": "float",
      "DEFAULT": 0.9,
      "MIN": 0.0,
      "MAX": 3.0
    },
    {
      "NAME": "uOrbCount",
      "TYPE": "float",
      "DEFAULT": 14.0,
      "MIN": 6.0,
      "MAX": 20.0
    },
    {
      "NAME": "uDetune",
      "TYPE": "float",
      "DEFAULT": 0.18,
      "MIN": 0.0,
      "MAX": 0.6
    },
    {
      "NAME": "uOrbSize",
      "TYPE": "float",
      "DEFAULT": 0.022,
      "MIN": 0.008,
      "MAX": 0.05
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
    }
  ]
}*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    vec3 col = vec3(0.0);
    
    float t = mod(TIME * uSpeed, 8.0);
    float audioMod = pow(clamp(uAudioMid, 0.0, 1.0), 2.5);
    
    for (int i = 0; i < 20; i++) {
        if (float(i) >= uOrbCount) continue;
        float fi = float(i);
        float freq = 0.5 + (fi + 1.0) * uDetune;
        float angle = 0.6 * sin(t * freq + fi * 0.3) * (1.0 + 0.3 * audioMod);
        
        vec2 pivot = vec2(-0.7 + fi * (1.4 / max(uOrbCount - 1.0, 1.0)), 0.6);
        vec2 orbPos = pivot + vec2(sin(angle), -cos(angle)) * 0.7;
        
        vec2 pa = uv - pivot;
        vec2 ba = orbPos - pivot;
        float h = clamp(dot(pa, ba) / dot(ba, ba), 0.0, 1.0);
        float threadD = length(pa - ba * h);
        col += vec3(0.05, 0.15, 0.3) * smoothstep(0.003, 0.001, threadD);
        
        float orbD = length(uv - orbPos);
        float sz = uOrbSize * (1.0 + 0.5 * audioMod);
        vec3 orbCol = mix(vec3(0.1, 0.9, 1.0), vec3(0.7, 0.2, 1.0), sin(fi + t) * 0.5 + 0.5);
        orbCol += vec3(1.0) * smoothstep(sz, 0.0, orbD);
        col += orbCol * smoothstep(sz * 2.0, 0.0, orbD);
    }
    
    col = (1.0 - exp(-col * 1.3));
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    col *= smoothstep(0.02, 0.08, luma);
    
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
